import { BrowserRouter, Link, Route, Routes } from "react-router-dom";
import { AppBar, Toolbar, Typography, Button, Container } from "@mui/material";

import Pessoas from "./pages/Pessoas";
import Categorias from "./pages/Categorias";
import Transacoes from "./pages/Transacoes";
import RelatorioPessoa from "./pages/RelatorioPessoa";

function App() {
  return (
    <BrowserRouter>
      <AppBar position="static">
        <Toolbar>
          <Typography variant="h6" sx={{ flexGrow: 1 }}>
            Controle de Gastos
          </Typography>

          <Button color="inherit" component={Link} to="/">
            Pessoas
          </Button>
          <Button color="inherit" component={Link} to="/categorias">
            Categorias
          </Button>
          <Button color="inherit" component={Link} to="/transacoes">
            Transações
          </Button>
          <Button color="inherit" component={Link} to="/relatorios">
            Relatório
          </Button>
        </Toolbar>
      </AppBar>

      <Container sx={{ mt: 4 }}>
        <Routes>
          <Route path="/" element={<Pessoas />} />
          <Route path="/categorias" element={<Categorias />} />
          <Route path="/transacoes" element={<Transacoes />} />
          <Route path="/relatorios" element={<RelatorioPessoa />} />
        </Routes>
      </Container>
    </BrowserRouter>
  );
}

export default App;
