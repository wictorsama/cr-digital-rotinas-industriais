import { Route, Routes } from 'react-router'
import { Layout } from './componentes/Layout'
import { Painel } from './telas/Painel'
import { ResumoReuniao } from './telas/ResumoReuniao'
import { Reunioes } from './telas/Reunioes'

export function App() {
  return (
    <Layout>
      <Routes>
        <Route path="/" element={<Painel />} />
        <Route path="/reunioes" element={<Reunioes />} />
        <Route path="/reunioes/:id" element={<ResumoReuniao />} />
        <Route path="*" element={<p className="estado">Página não encontrada.</p>} />
      </Routes>
    </Layout>
  )
}
