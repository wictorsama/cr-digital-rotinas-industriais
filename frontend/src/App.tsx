import { Route, Routes } from 'react-router'
import { Layout } from './componentes/Layout'
import { Painel } from './telas/Painel'

export function App() {
  return (
    <Layout>
      <Routes>
        <Route path="/" element={<Painel />} />
        <Route path="*" element={<p className="estado">Página não encontrada.</p>} />
      </Routes>
    </Layout>
  )
}
