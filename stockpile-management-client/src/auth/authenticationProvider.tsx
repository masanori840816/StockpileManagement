import { useEffect, useState, type ReactNode } from 'react';
import { AuthenticationContext } from './authenticationContext';
import type { LoggedinUser } from './authenticationType';

export const AuthenticationProvider = ({children}: { children: ReactNode }) => {
    const [user, setUser] = useState<LoggedinUser | null>(null);
    const [authenticated, setAuthenticated] = useState<boolean>(false);
    const [checking, setChecking] = useState<boolean>(false);

    const login = async (email: string, password: string) => {
        const res = await fetch(`/stockpiles/api/auth/login`, {
            mode: 'cors',
            method: 'POST',
            credentials: 'same-origin',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ email, password })
        });
        if(res.ok) {
            setAuthenticated(true);
            await check();
            return true;  
        }
        setAuthenticated(false);
        return false;
    };
        
    const logout = async () => {
        const res = await fetch(`/stockpiles/api/auth/logout`, {
            mode: 'cors',
            method: 'POST',
            credentials: 'same-origin',
        });
        if(res.ok) {
            setUser(null);
            setAuthenticated(false);
            return true;
        };
        return false;
    };
        
    const check = async () => {
        try {
            setChecking(true);
            const res = await fetch(`/stockpiles/api/auth/session`, {
                mode: 'cors',
                method: 'GET',
                credentials: 'same-origin',
            });
            const authenticated = res.ok;
            setAuthenticated(authenticated);
            if(authenticated) {
                // TODO: set user
                return authenticated;
            }
            setUser(null);
            return false;
        }catch {
            setAuthenticated(false);
            setUser(null);
            return false;
        }finally {
            setChecking(false);
        }
    };
    useEffect(() => {
        check();
    }, []);
    return <AuthenticationContext.Provider value={{ user, authenticated, checking, login, logout, check }}>
        {children}
    </AuthenticationContext.Provider>
}
