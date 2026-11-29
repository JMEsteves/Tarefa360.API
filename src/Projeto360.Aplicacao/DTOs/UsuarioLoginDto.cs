namespace Projeto360.Aplicacao.DTOs;

public class UsuarioLoginDto
{
    public int Usuario { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; }
}
