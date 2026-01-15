import { api } from "../api/axios";
/**
 * Service responsável por centralizar as chamadas HTTP
 * relacionadas aos relatórios.
 */
export interface PessoaTotais {
  pessoaId: number;
  nome: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

export const relatorioService = {
  totaisPorPessoa: (pessoaId: number) =>
    api
      .get(`/relatorios/totais-por-pessoa/${pessoaId}`)
      .then(res => res.data),

  totaisPorCategoriaPessoa: (pessoaId: number) =>
    api
      .get(`/relatorios/pessoa/${pessoaId}/categorias`)
      .then(res => res.data),
};