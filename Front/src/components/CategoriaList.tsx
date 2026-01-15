import { useState } from "react";
import {
  List,
  ListItem,
  ListItemText,
  IconButton,
  Divider,
  Alert,
} from "@mui/material";
import DeleteIcon from "@mui/icons-material/Delete";
import axios from "axios";
import { FinalidadeCategoria, type Categoria } from "../types/Categoria";
import { categoriaService } from "../services/categoriaService";
import ConfirmDialog from "./ConfirmacaoDialog";

interface Props {
  categorias: Categoria[];
  onDeleted: () => void;
}

/**
 * Componente responsável por listar categorias cadastradas.
 *
 * Funcionalidades:
 * - Exibição da descrição e finalidade da categoria
 * - Exclusão de categorias com confirmação
 * - Exibição de erros retornados pela API
 */

function finalidadeLabel(finalidade: FinalidadeCategoria) {
  switch (finalidade) {
    case FinalidadeCategoria.Despesa:
      return "Despesa";
    case FinalidadeCategoria.Receita:
      return "Receita";
    case FinalidadeCategoria.Ambas:
      return "Ambas";
    default:
      return "";
  }
}

export function CategoriaList({ categorias, onDeleted }: Props) {
  const [selecionada, setSelecionada] = useState<Categoria | null>(null);
  const [erro, setErro] = useState<string | null>(null);

  async function confirmarExclusao() {
    if (!selecionada) return;

    setErro(null);

    try {
      await categoriaService.remover(selecionada.id);
      setSelecionada(null);
      onDeleted();
    } catch (e: unknown) {
      let mensagem = "Erro ao excluir categoria";

      if (axios.isAxiosError(e)) {
        mensagem =
          e.response?.data?.error ??
          e.response?.data ??
          mensagem;
      }

      setErro(mensagem);
      setSelecionada(null);
    }
  }

  return (
    <>
      {erro && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {erro}
        </Alert>
      )}

      <List>
        {categorias.map((c) => (
          <div key={c.id}>
            <ListItem
              secondaryAction={
                <IconButton
                  edge="end"
                  color="error"
                  onClick={() => setSelecionada(c)}
                >
                  <DeleteIcon />
                </IconButton>
              }
            >
              <ListItemText
                primary={c.descricao}
                secondary={`Finalidade: ${finalidadeLabel(
                  c.finalidade
                )}`}
              />
            </ListItem>
            <Divider />
          </div>
        ))}
      </List>

      <ConfirmDialog
        open={!!selecionada}
        title="Excluir Categoria"
        description={`Tem certeza que deseja excluir a categoria "${selecionada?.descricao}"?`}
        onConfirm={confirmarExclusao}
        onClose={() => setSelecionada(null)}
        />
    </>
  );
}
