using System.Linq;
using Conduit.Domain;
using Microsoft.EntityFrameworkCore;

namespace Conduit.Features.Articles;

public static class ArticleExtensions
{
    public static IQueryable<Article> GetAllData(this DbSet<Article> articles) =>
        articles
            .Include(x => x.Author)
            .Include(x => x.ArticleFavorites)
            .Include(x => x.ArticleTags)
            .AsNoTracking();


            public static ArticleDto ToDto(this Article article) => new (
                article.Slug,
                article.Title,
                article.Description,
                article.Body,
                article.TagList,
                article.CreatedAt,
                article.UpdatedAt,
                article.Favorited,
                article.FavoritesCount,
                article.Author is null ? null : new AuthorDto(
                    article.Author.Username,
                    article.Author.Bio,
                    article.Author.Image,
                    article.Author.IsFollowedByCurrentUser));
};

