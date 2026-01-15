import { useEffect, useState } from "react";
import {
  Typography,
  List,
  ListItem,
  ListItemText,
  Divider,
  IconButton,
} from "@mui/material";
import DeleteIcon from "@mui/icons-material/Delete";

import { pessoaService } from "../services/pessoaService";
import GridForm from "../components/GridForm";
import ConfirmDialog from "../components/ConfirmacaoDialog";
import PessoaForm from "../components/PessoasForm";
import type { Pessoa } from "../types/Pessoa";

/**
 * Página responsável pelo gerenciamento de pessoas.
 *
 * Funcionalidades:
 * - Listar pessoas cadastradas
 * - Criar novas pessoas
 * - Excluir pessoas com confirmação prévia
 */

export default function Pessoas() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [open, setOpen] = useState(false);
  const [pessoaSelecionada, setPessoaSelecionada] = useState<number | null>(null);

  function carregar() {
    pessoaService.listar().then(setPessoas);
  }

  function abrirConfirmacao(id: number) {
    setPessoaSelecionada(id);
    setOpen(true);
  }

  async function confirmarExclusao() {
    if (pessoaSelecionada == null) return;

    await pessoaService.remover(pessoaSelecionada);

    setOpen(false);
    setPessoaSelecionada(null);
    carregar();
  }

  useEffect(() => {
    carregar();
  }, []);

  return (
    <>
      <GridForm
        title="Pessoas"
        form={<PessoaForm onCreated={carregar} />}
        list={
          <>
            <Typography variant="h6" gutterBottom>
              Pessoas Cadastradas
            </Typography>

            <List>
              {pessoas.map((p, index) => (
                <div key={p.id}>
                  <ListItem
                    secondaryAction={
                      <IconButton
                        edge="end"
                        color="error"
                        onClick={() => abrirConfirmacao(p.id)}
                      >
                        <DeleteIcon />
                      </IconButton>
                    }
                  >
                    <ListItemText
                      primary={p.nome}
                      secondary={`Idade: ${p.idade}`}
                    />
                  </ListItem>

                  {index < pessoas.length - 1 && <Divider />}
                </div>
              ))}
            </List>
          </>
        }
      />

      <ConfirmDialog
        open={open}
        title="Excluir pessoa"
        description="Tem certeza que deseja excluir esta pessoa? Essa ação não poderá ser desfeita e excluira todas as transações relacionadas a essa pessoa."
        onConfirm={confirmarExclusao}
        onClose={() => setOpen(false)}
      />
    </>
  );
}
