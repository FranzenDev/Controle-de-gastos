import { useEffect, useState } from "react";
import { Typography } from "@mui/material";
import { categoriaService } from "../services/categoriaService";
import CategoriaForm from "../components/CategoriaForm";
import { CategoriaList } from "../components/CategoriaList";
import GridForm from "../components/GridForm";
import type { Categoria } from "../types/Categoria";
/**
 * Página responsável pelo gerenciamento de categorias.
 *
 * Funcionalidades:
 * - Listar categorias cadastradas
 * - Criar novas categorias
 * - Remover categorias existentes
 */
export default function Categorias() {
  const [categorias, setCategorias] = useState<Categoria[]>([]);

  async function carregar() {
    const dados = await categoriaService.listar();
    setCategorias(dados);
  }

useEffect(() => {
  async function init() {
    await carregar();
  }

  init();
}, []);
  return (
    <>
      <GridForm
        title="Categorias"
        form={<CategoriaForm onCreated={carregar} />}
        list={
          <>
            <Typography variant="h6" gutterBottom>
              Categorias Cadastradas
            </Typography>

            <CategoriaList
              categorias={categorias}
              onDeleted={carregar}
            />
          </>
        }
      />
    </>
  );
}
