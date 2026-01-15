import { useState } from "react";
import {
  Typography,
  TextField,
  Stack,
  Alert,
  Select,
  MenuItem,
} from "@mui/material";
import { LoadingButton } from "@mui/lab";

import { categoriaService } from "../services/categoriaService";
import { FinalidadeCategoria } from "../types/Categoria";
import { extrairMensagemErro } from "../api/apiError";

interface Props {
  onCreated: () => void;
}
/**
 * Formulário responsável pela criação de categorias.
 *
 * Funcionalidades:
 * - Cadastro de categorias com descrição e finalidade
 * - Exibição de mensagens de erro vindas da API
 * - Feedback visual de carregamento durante a submissão
 */
export default function CategoriaForm({ onCreated }: Props) {
  const [descricao, setDescricao] = useState("");
  const [finalidade, setFinalidade] = useState<FinalidadeCategoria>(
    FinalidadeCategoria.Despesa
  );
  const [erro, setErro] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  async function salvar() {
    setErro(null);
    setIsLoading(true);

    try {
      await categoriaService.criar({
        descricao,
        finalidade,
      });

      setDescricao("");
      setFinalidade(FinalidadeCategoria.Despesa);
      onCreated();
    } catch (e) {
      setErro(extrairMensagemErro(e));
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <>
      <Typography variant="h6" gutterBottom>
        Cadastrar Categoria
      </Typography>

      <Stack spacing={2}>
        {erro && <Alert severity="error">{erro}</Alert>}

        <TextField
          label="Descrição"
          value={descricao}
          onChange={(e) => setDescricao(e.target.value)}
          fullWidth
          disabled={isLoading}
        />

        <Select
          value={finalidade}
          onChange={(e) =>
            setFinalidade(Number(e.target.value) as FinalidadeCategoria)
          }
          fullWidth
          disabled={isLoading}
        >
          <MenuItem value={0}>Despesa</MenuItem>
          <MenuItem value={1}>Receita</MenuItem>
          <MenuItem value={2}>Ambas</MenuItem>
        </Select>

        <LoadingButton
          variant="contained"
          loading={isLoading}
          onClick={salvar}
        >
          Salvar
        </LoadingButton>
      </Stack>
    </>
  );
}
