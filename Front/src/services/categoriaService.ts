import { api } from "../api/axios";
import type { Categoria, CategoriaCreate } from "../types/Categoria";
/**
 * Service responsável por centralizar as chamadas HTTP
 * relacionadas às categorias.
 */
export const categoriaService = {
  listar: async (): Promise<Categoria[]> => {
    const response = await api.get("/categorias");
    return response.data;
  },

  criar: async (data: CategoriaCreate): Promise<Categoria> => {
    const response = await api.post("/categorias", data);
    return response.data;
  },
  
   async remover(id: number) {
    await api.delete(`/categorias/${id}`);
  },
};
