using BLL.Interfaces;
using BLL.ViewModels;
using DAL.Models;
using DAL.Repository.Interface;

namespace BLL.Services
{
    public class PromotionService : IPromotionService
    {
        private readonly IPromotionRepository _promotionRepository;
        private readonly IGenericRepository<PromotionType> _promotionTypeRepository;
        private readonly IGenericRepository<PromotionCondition> _promotionConditionRepository;
        private readonly IGenericRepository<PromotionAction> _promotionActionRepository;

        public PromotionService(IPromotionRepository promotionRepository,
                                IGenericRepository<PromotionType> promotionTypeRepository,
                                IGenericRepository<PromotionCondition> promotionConditionRepository,
                                IGenericRepository<PromotionAction> promotionActionRepository)
        {
            _promotionRepository = promotionRepository;
            _promotionTypeRepository = promotionTypeRepository;
            _promotionConditionRepository = promotionConditionRepository;
            _promotionActionRepository = promotionActionRepository;
        }

        public async Task<int> CreateAsync(CreatePromotionVM model)
        {
            var promo = new Promotion
            {
                Name = model.Name,
                TypeId = new PromotionType { Id = model.TypeId }, 
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Priority = model.Priority,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatetAt = DateTime.UtcNow
            };

            var type = await _promotionTypeRepository.GetByIdAsync(model.TypeId);
            if (type != null) promo.TypeId = type;

            await _promotionRepository.AddAsync(promo);
            await _promotionRepository.SaveChangesAsync();
            return promo.Id;
        }

        public async Task AddConditionAsync(int id, AddPromotionConditionVM model)
        {
            var condition = new PromotionCondition
            {
                PromotionId = id,
                Field = model.Field,
                Operator = model.Operator,
                Value = model.Value
            };

            await _promotionConditionRepository.AddAsync(condition);
            await _promotionConditionRepository.SaveChangesAsync();
        }

        public async Task AddActionAsync(int id, AddPromotionActionVM model)
        {
            var action = new PromotionAction
            {
                PromotionId = id,
                ActionType = model.ActionType,
                Value = model.Value
            };

            await _promotionActionRepository.AddAsync(action);
            await _promotionActionRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<PromotionResponseVM>> GetAllAsync(bool? active)
        {
            var promotions = await _promotionRepository.GetPromotionsWithConditionsAndActionsAsync();
            
            if (active.HasValue)
            {
                promotions = promotions.Where(p => p.IsActive == active.Value);
            }

            return promotions.Select(p => new PromotionResponseVM
            {
                Id = p.Id,
                Name = p.Name,
                Type = p.TypeId?.Name ?? "General",
                AppliedConditions = p.PromotionCondition.Select(c => $"{c.Field} {c.Operator} {c.Value}").ToList(),
                AppliedActions = p.PromotionActions.Select(a => $"{a.ActionType} {a.Value}").ToList()
            });
        }
    }
}
