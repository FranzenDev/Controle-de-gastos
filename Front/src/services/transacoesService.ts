import { api } from "../api/axios";
import type { Transacao, TransacaoCreate } from "../types/Transacao";
/**
 * Service responsável por centralizar as chamadas HTTP
 * relacionadas às transações.
 */
export const transacaoService = {
  listar: async (): Promise<Transacao[]> => {
    const response = await api.get("/transacoes");
    return response.data;
  },

  criar: async (data: TransacaoCreate): Promise<Transacao> => {
    const response = await api.post("/transacoes", data);
    return response.data;
  },
};
