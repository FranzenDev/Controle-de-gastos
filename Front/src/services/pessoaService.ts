import { api } from "../api/axios";
import type { Pessoa, PessoaCreate } from "../types/Pessoa";
import type { PessoaCategoriaTotais } from "../types/PessoaCategoriaTotais";
/**
 * Service responsável por centralizar as chamadas HTTP
 * relacionadas às pessoas.
 */

export const pessoaService = {
  listar: async (): Promise<Pessoa[]> => {
    const res = await api.get("/pessoas");
    return res.data;
  },

  criar: async (data: PessoaCreate): Promise<Pessoa> => {
    const res = await api.post("/pessoas", data);
    return res.data;
  },

  remover: async (id: number) => {
    await api.delete(`/pessoas/${id}`);
  },
  
};

async function totaisPorCategoriaPessoa(pessoaId: number) {
  const response = await api.get<PessoaCategoriaTotais[]>(
    `/relatorios/pessoa/${pessoaId}/categorias`
  );
  return response.data;
}

export const relatorioService = {
  totaisPorCategoriaPessoa,
};