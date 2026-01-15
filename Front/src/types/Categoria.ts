export enum FinalidadeCategoria {
  Despesa = 0,
  Receita = 1,
  Ambas = 2,
}

export interface Categoria {
  id: number;
  descricao: string;
  finalidade: FinalidadeCategoria;
}

export interface CategoriaCreate {
  descricao: string;
  finalidade: FinalidadeCategoria;
}
