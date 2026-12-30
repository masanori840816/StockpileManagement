import {
  BrowserRouter,
  Routes,
  Route
} from 'react-router-dom';
import { RegisterPage } from './RegisterPage';
import { EditPage } from './EditPage';
import { TopPage } from './TopPage';

import './App.css'
import { AuthenticationProvider } from './auth/authenticationProvider';
import { ProtectedRoute } from './auth/protectedRoute';
import { LoginPage } from './LoginPage';

function App() {

  return (
    <>
      <AuthenticationProvider>
        <BrowserRouter basename='/stockpiles/'>
          <Routes>
            <Route path='/pages/login' element={<LoginPage />} />
            <Route element={<ProtectedRoute />}>
              <Route path='/' element={<TopPage />} />
              <Route path='/pages/register' element={<RegisterPage />} />
              <Route path='/pages/edit' element={<EditPage />} />
            </Route>
          </Routes>
        </BrowserRouter>
      </AuthenticationProvider>
    </>
  )
}

export default App
