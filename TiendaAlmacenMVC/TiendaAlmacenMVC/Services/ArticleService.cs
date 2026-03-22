
using AutoMapper;
using TiendaAlmacenMVC.DTOs;
using TiendaAlmacenMVC.Models;
using TiendaAlmacenMVC.Repositories;

namespace TiendaAlmacenMVC.Services
{
    public class ArticleService : IArticleService
    {
        private readonly IArticleRepository _repository;
        private readonly IMapper _mapper;

        public ArticleService(IArticleRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ArticleDto>> GetAllAsync()
        {
            var articles = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ArticleDto>>(articles);
        }

        public async Task<ArticleDto> GetByIdAsync(int id)
        {
            var article = await _repository.GetByIdAsync(id);
            return _mapper.Map<ArticleDto>(article);
        }

        public async Task CreateAsync(ArticleDto dto)
        {
            var article = _mapper.Map<Article>(dto);
            await _repository.AddAsync(article);
        }

        public async Task UpdateAsync(int id, ArticleDto dto)
        {
            var article = await _repository.GetByIdAsync(id);
            if (article != null)
            {
                _mapper.Map(dto, article);
                await _repository.UpdateAsync(article);
            }
        }

        public async Task DeleteAsync(int id) => await _repository.DeleteAsync(id);
    }
}