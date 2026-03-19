using BLL.Interfaces;
using BLL.ViewModels;
using DAL.Models;
using DAL.Models.Enums;
using DAL.Repository.Interface;

namespace BLL.Services
{
    public class PricingRuleService : IPricingRuleService
    {
        private readonly IPricingRuleRepository _pricingRuleRepository;
        private readonly IGenericRepository<RuleCondition> _ruleConditionRepository;
        private readonly IGenericRepository<RuleAction> _ruleActionRepository;

        public PricingRuleService(IPricingRuleRepository pricingRuleRepository, 
                                  IGenericRepository<RuleCondition> ruleConditionRepository, 
                                  IGenericRepository<RuleAction> ruleActionRepository)
        {
            _pricingRuleRepository = pricingRuleRepository;
            _ruleConditionRepository = ruleConditionRepository;
            _ruleActionRepository = ruleActionRepository;
        }

        public async Task<int> CreateAsync(CreatePricingRuleVM model)
        {
            var rule = new PricingRule
            {
                Name = model.Name,
                Priority = model.Priority,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _pricingRuleRepository.AddAsync(rule);
            await _pricingRuleRepository.SaveChangesAsync();
            return rule.Id;
        }

        public async Task AddConditionAsync(int id, AddRuleConditionVM model)
        {
            var condition = new RuleCondition
            {
                RuleId = id,
                Field = model.Field,
                Operator = model.Operator,
                Value = model.Value
            };

            await _ruleConditionRepository.AddAsync(condition);
            await _ruleConditionRepository.SaveChangesAsync();
        }

        public async Task AddActionAsync(int id, AddRuleActionVM model)
        {
            if (!Enum.TryParse<AdjustmentType>(model.AdjustmentType, true, out var adjustmentType))
            {
                adjustmentType = AdjustmentType.Fixed;
            }

            var action = new RuleAction
            {
                RuleId = id,
                AdjustmentType = adjustmentType,
                Value = model.Value
            };

            await _ruleActionRepository.AddAsync(action);
            await _ruleActionRepository.SaveChangesAsync();
        }
    }
}
