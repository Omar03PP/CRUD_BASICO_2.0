using System.ComponentModel.DataAnnotations;

namespace GameLog.Models;

/// <summary>
/// Represents a video game that the user has finished.
/// </summary>
public class Game
{
    /// <summary>
    /// Unique identifier. EF Core uses it as the primary key.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Title of the game. Required, up to 100 characters.
    /// </summary>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Platform where the game was finished. Required, up to 50 characters.
    /// </summary>
    [Required(ErrorMessage = "La plataforma es obligatoria.")]
    [StringLength(50, ErrorMessage = "La plataforma no puede superar los 50 caracteres.")]
    public string Platform { get; set; } = string.Empty;
}