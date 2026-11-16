using System;
using System.Collections.Generic;

namespace Conduit.Features.Articles;

public record AuthorDto(
   string? Username,
    string? Bio,
    string? Image,
    bool Following
);


public record ArticleDto(
    string? Slug,
    string? Title,
    string? Description,
    string? Body,
    List<string> TagList,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    bool Favorited,
    int FavoritesCount,
    AuthorDto? Author
);