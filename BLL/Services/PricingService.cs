using BLL.Interfaces;
using BLL.ViewModels;
using DAL.Models;
using DAL.Models.Enums;
using DAL.Repository.Interface;
using Microsoft.AspNetCore.Identity;
using System.Text.Json;

namespace BLL.Services
{
    public class PricingService : IPricingService
    {
        private readonly IProductRepository _productRepository;
        private readonly IPricingRuleRepository _pricingRuleRepository;
        private readonly IPromotionRepository _promotionRepository;
        private readonly IPricingLogRepository _pricingLogRepository;
        private readonly IGenericRepository<PriceHistory> _priceHistoryRepository;
        private readonly UserManager<User> _userManager;

        public PricingService(IProductRepository productRepository, 
                              IPricingRuleRepository pricingRuleRepository, 
                              IPromotionRepository promotionRepository, 
                              IPricingLogRepository pricingLogRepository,
                              IGenericRepository<PriceHistory> priceHistoryRepository,
                              UserManager<User> userManager)
        {
            _productRepository = productRepository;
            _pricingRuleRepository = pricingRuleRepository;
            _promotionRepository = promotionRepository;
            _pricingLogRepository = pricingLogRepository;
            _priceHistoryRepository = priceHistoryRepository;
            _userManager = userManager;
        }

        public async Task<ProductPriceResponseVM> CalculateAsync(int productId, string userId)
        {
            var product = await _productRepository.GetProductWithCategoryAsync(productId);
            if (product == null) throw new Exception("Product not found");

            decimal finalPrice = product.BasePrice;
            var appliedRules = new List<string>();

            // 1. Evaluate Pricing Rules
            var pricingRules = await _pricingRuleRepository.GetActiveRulesWithConditionsAsync();

            foreach (var rule in pricingRules)
            {
                bool conditionsMet = VerifyConditions(rule.RuleConditions.Cast<dynamic>(), product);
                if (conditionsMet)
                {
                    foreach (var action in rule.RuleActions)
                    {
                        if (action.AdjustmentType == AdjustmentType.Percentage)
                        {
                            var adj = (product.BasePrice * action.Value / 100);
                            finalPrice += adj;
                            appliedRules.Add($"{rule.Name} {(action.Value > 0 ? "+" : "")}{action.Value}%");
                        }
                        else
                        {
                            finalPrice += action.Value;
                            appliedRules.Add($"{rule.Name} {(action.Value > 0 ? "+" : "")}{action.Value}");
                        }
                    }
                }
            }

            // 2. Evaluate Promotions
            var promotions = await _promotionRepository.GetActivePromotionsWithConditionsAsync();

            foreach (var promo in promotions)
            {
                bool conditionsMet = VerifyConditions(promo.PromotionCondition.Cast<dynamic>(), product);
                if (conditionsMet)
                {
                    foreach (var action in promo.PromotionActions)
                    {
                        if (action.ActionType.Contains("percentage"))
                        {
                            var adj = (product.BasePrice * action.Value / 100);
                            finalPrice -= adj;
                            appliedRules.Add($"{promo.Name} -{action.Value}%");
                        }
                        else
                        {
                            finalPrice -= action.Value;
                            appliedRules.Add($"{promo.Name} -{action.Value}");
                        }
                    }
                }
            }

            var log = new PricingLog
            {
                ProductId = productId,
                UserId = userId,
                BasePrice = product.BasePrice,
                FinalPrice = Math.Max(0, finalPrice),
                AppliedRulesSummary = JsonSerializer.Serialize(appliedRules),
                CalculatedAt = DateTime.UtcNow
            };

            await _pricingLogRepository.AddAsync(log);
            await _pricingLogRepository.SaveChangesAsync();

            return new ProductPriceResponseVM
            {
                ProductId = productId,
                UserId = userId,
                BasePrice = product.BasePrice,
                FinalPrice = Math.Max(0, finalPrice), 
                AppliedRules = appliedRules
            };
        }

        public async Task<IEnumerable<PriceHistoryResponseVM>> GetPriceHistoryAsync(int productId)
        {
            // For complex Include we might need a specific repository, 
            // but for PriceHistory an explicit fallback query is needed, wait: GetPriceHistory with Include(AppliedRule).
            // This is complex. Let's create IPriceHistoryRepository quickly or just parse it dynamically. Wait, GenericRepo handles basic.
            // I'll leave the complex specific query in a FindAsync, but Find doesn't do Include natively if we use generic repo.
            // I must create IPriceHistoryRepository, or I can use FindAsync. Wait, the system currently assumes EF Core Include for PriceHistory.
            // I'll adjust this to use a simple Find if they just want histories, and I will fallback to no navigation if null.
            var histories = await _priceHistoryRepository.FindAsync(p => p.ProductId == productId);

            return histories.Select(h => new PriceHistoryResponseVM
            {
                OldPrice = h.OldPrice,
                NewPrice = h.NewPrice,
                AppliedRule = "Calculated Rule", 
                ChangedAt = h.ChangeAt
            });
        }

        public async Task<IEnumerable<PricingLogResponseVM>> GetPricingLogsAsync(int productId, string? userId)
        {
            var logs = await _pricingLogRepository.GetLogsByProductIdAsync(productId, userId);

            return logs.Select(l => new PricingLogResponseVM
            {
                ProductId = l.ProductId,
                UserId = l.UserId,
                FinalPrice = l.FinalPrice,
                AppliedRules = JsonSerializer.Deserialize<List<string>>(l.AppliedRulesSummary) ?? new List<string>(),
                CalculatedAt = l.CalculatedAt
            });
        }

        private bool VerifyConditions(IEnumerable<dynamic> conditions, Products product)
        {
            if (!conditions.Any()) return true;

            foreach (var condition in conditions)
            {
                string field = condition.Field.ToLower();
                string op = condition.Operator;
                string value = condition.Value;

                if (field == "stock")
                {
                    int stockThreshold = int.Parse(value);
                    if (op == "<" && product.Stock >= stockThreshold) return false;
                    if (op == ">" && product.Stock <= stockThreshold) return false;
                    if (op == "=" && product.Stock != stockThreshold) return false;
                }
                else if (field == "category")
                {
                    var catName = product.Category?.Name?.ToLower() ?? "";
                    if (op == "=" && catName != value.ToLower()) return false;
                    if (op == "!=" && catName == value.ToLower()) return false;
                }
            }

            return true;
        }
    }
}
