using System.ComponentModel.DataAnnotations;
using Recomenda.Domain.Entities;
using Recomenda.Domain.Enums;

namespace Recomenda.Application.DTOs;

/// <summary>
/// DTO de requisição para criação de filme.
/// Utilizamos 'record' pela imutabilidade e facilidade de comparação de dados.
/// No caso, record são um tipo especial focado em dados.
/// </summary>
/// <param name="titleM">Título do filme.</param>
/// <param name="descriptionM">Descrição do filme.</param>
/// <param name="releaseDateTimeM">Data de lançamento.</param>
/// <param name="contentTypeM">Tipo do conteúdo.</param>
public record MovieRequest(
    string titleM,
    string descriptionM,
    DateTime releaseDateTimeM,
    
    [property: Required(ErrorMessage = "O tipo de conteúdo é obrigatório")]
    [property: EnumDataType(typeof(ContentTypeEnum), ErrorMessage = "Tipo de conteúdo inválido")]
    
    ContentTypeEnum contentTypeM
    
) : ContentRequest(titleM, descriptionM, releaseDateTimeM)
{
    // Poderiamos usar o AutoMapper, mas como será pago vamos usar na mão
    
    // O DTO recebe os dados do Movie (title, description, releaseDateTime), mas no ToDomain(), você fixa o 'false' e o [] que o Domain exige:
    public Movie ToDomain() => new Movie(
                                    title, 
                                    description, 
                                    releaseDateTime,
                                    false,
                                    false,
                                    []);

    /* Lembrete: Isso é um método!
     Forma tradicional de se fazer:
     
    public Movie ToDomain()
    {
        Movie movie = new Movie(title, description, releaseDateTime, false, null);
        return movie;
    }
    */
};