using System.ComponentModel.DataAnnotations;
using Recomenda.Domain.Entities;
using Recomenda.Domain.Enums;

namespace Recomenda.Application.DTOs;

/// <summary>
/// DTO (Data Transfer Object) para entrada de dados de Filmes.
/// Utilizamos 'record' pela imutabilidade e facilidade de comparação de dados.
/// No caso, record são um tipo especial focado em dados.
/// </summary>
public record MovieRequest(

    //Tudo dentro do parênteses é passagem de parâmetro da função...
    
    //Fluent Validation - Package / Validação de dados utilizando expressões lambda para definir regras
    [Required(ErrorMessage = "The field title is required")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "The field title must be between 2 and 100 characters")]
    string titleM,

    [Required(ErrorMessage = "The field description is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "The field description must be between 2 and 100 characters")]
    string descriptionM,

    [Required(ErrorMessage = "The field releaseYear is required")]
    [Range(1888, 2026, ErrorMessage = "The field year must be between 1888 and 2026")]
    DateTime releaseDateTimeM,
    
    ContentTypeEnum contentTypeM
    
) : ContentRequest(titleM, descriptionM, releaseDateTimeM)
{
    // Poderiamos usar o AutoMapper, mas como será pago vamos usar na mão
    
    // O DTO recebe os dados do Movie (title, description, releaseDateTime), mas no ToDomain(), você fixa o 'false' e o 'null' que o Domain exige:
    public Movie ToDomain() => new Movie(title, description, releaseDateTime, false, null);
    
    /* Lembrete: Isso é um método!
     Forma tradicional de se fazer:
     
    public Movie ToDomain()
    {
        Movie movie = new Movie(title, description, releaseDateTime, false, null);
        return movie;
    }
    */
};