namespace CadastroUsuario.Application.DTOs
{
    public record LoginResponse
    {
        public string Token { get; set; } = null!;
        public bool Succeeded { get; set; }
    }
}