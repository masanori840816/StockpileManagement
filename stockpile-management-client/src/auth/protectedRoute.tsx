import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { useAuthentication } from './authenticationContext';
import type { JSX } from 'react/jsx-runtime';

export function ProtectedRoute(): JSX.Element|null {
    const auth = useAuthentication();
    const location = useLocation();
    if(auth?.checking) {
        return null;
    }
    if(auth?.authenticated) {
        return <Outlet />;
    }
    return <Navigate to='/pages/login'
        state={{ from: location.pathname + location.search }} replace />;
}