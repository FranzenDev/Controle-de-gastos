import axios from "axios";

export function extrairMensagemErro(e: unknown): string {
  if (!axios.isAxiosError(e)) {
    return "Erro inesperado ao processar a requisição.";
  }

  const data = e.response?.data;

  // Erro simples (string)
  if (typeof data === "string") {
    return data;
  }

  // Erro de negócio customizado
  if (data?.error) {
    return data.error;
  }

  // Erros de validação (ModelState / FluentValidation)
  if (data?.errors) {
    return Object.values(data.errors)
      .flat()
      .join("\n");
  }

  return "Erro inesperado ao processar a requisição.";
}
