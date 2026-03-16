namespace Recomenda.Application.DTOs;

public abstract record ContentRequest(
    string title,
    string description,
    DateTime releaseDateTime
    );