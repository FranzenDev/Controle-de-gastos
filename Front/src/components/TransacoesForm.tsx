import { useEffect, useState } from "react";
import {
  Typography,
  TextField,
  Button,
  Stack,
  Select,
  MenuItem,
  Alert,
} from "@mui/material";
import { pessoaService } from "../services/pessoaService";
import { categoriaService } from "../services/categoriaService";
import axios from "axios";
import { transacaoService } from "../services/transacoesService";
import type { Categoria } from "../types/Categoria";
import type { Pessoa } from "../types/Pessoa";
import { TipoTransacao, type TransacaoCreate } from "../types/Transacao";

interface Props {
  onCreated: () => void;
}
/**
 * Formulário responsável pelo registro de transações financeiras.
 *
 * Funcionalidades:
 * - Cadastro de transações do tipo receita ou despesa
 * - Associação com pessoa e categoria
 * - Exibição de mensagens de erro retornadas pela API
 */
export default function TransacaoForm({ onCreated }: Props) {
  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState<number | "">("");
  const [tipo, setTipo] = useState<TipoTransacao>(TipoTransacao.Despesa);
  const [pessoaId, setPessoaId] = useState<number>(0);
  const [categoriaId, setCategoriaId] = useState<number>(0);
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [erro, setErro] = useState<string | null>(null);

  useEffect(() => {
    pessoaService.listar().then(setPessoas);
    categoriaService.listar().then(setCategorias);
  }, []);

  async function salvar() {
    setErro(null);

    const dto: TransacaoCreate = {
      descricao,
      valor: Number(valor),
      tipo,
      pessoaId,
      categoriaId,
    };

    try {
      await transacaoService.criar(dto);

      // limpa formulário
      setDescricao("");
      setValor("");
      setTipo(TipoTransacao.Despesa);
      setPessoaId(0);
      setCategoriaId(0);

      onCreated();
    } catch (e) {
  let mensagem = "Erro inesperado ao criar transação";

  if (axios.isAxiosError(e)) {
    mensagem =
      e.response?.data?.error ??
      e.response?.data ??
      mensagem;
  }

  setErro(mensagem);
}
  }

  return (
    <>
      <Typography variant="h6" gutterBottom>
        Nova Transação
      </Typography>

      {erro && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {erro}
        </Alert>
      )}

      <Stack spacing={2}>
        <TextField
          label="Descrição"
          value={descricao}
          onChange={(e) => setDescricao(e.target.value)}
          fullWidth
        />

        <TextField
          label="Valor"
          type="number"
          value={valor}
          onChange={(e) => setValor(Number(e.target.value))}
          fullWidth
        />

        <Select
          value={tipo}
          onChange={(e) =>
            setTipo(Number(e.target.value) as TipoTransacao)
          }
          fullWidth
        >
          <MenuItem value={0}>Despesa</MenuItem>
          <MenuItem value={1}>Receita</MenuItem>
        </Select>

        <Select
          value={pessoaId}
          onChange={(e) => setPessoaId(Number(e.target.value))}
          fullWidth
        >
          <MenuItem value={0}>Selecione a Pessoa</MenuItem>
          {pessoas.map((p) => (
            <MenuItem key={p.id} value={p.id}>
              {p.nome}
            </MenuItem>
          ))}
        </Select>

        <Select
          value={categoriaId}
          onChange={(e) => setCategoriaId(Number(e.target.value))}
          fullWidth
        >
          <MenuItem value={0}>Selecione a Categoria</MenuItem>
          {categorias.map((c) => (
            <MenuItem key={c.id} value={c.id}>
              {c.descricao}
            </MenuItem>
          ))}
        </Select>

        <Button variant="contained" onClick={salvar}>
          Salvar
        </Button>
      </Stack>
    </>
  );
}
