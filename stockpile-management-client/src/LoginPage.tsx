import { useState, type JSX } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { useAuthentication } from './auth/authenticationContext';

export function LoginPage(): JSX.Element {
    const navigate = useNavigate();
    const auth = useAuthentication();
    const { state } = useLocation();
    const [submitting, setSubmitting] = useState(false);
    const [message, setMessage] = useState<string|null>(null);
    const handleSubmit = async (event: React.SubmitEvent<HTMLFormElement>): Promise<void> => {
        event.preventDefault();
        if(submitting) {
            return;
        }
        const data = new FormData(event.currentTarget);
        setSubmitting(true);
        setMessage('');
        try {
            const email = String(data.get('email') ?? '').trim();
            const password = String(data.get('password') ?? '').trim();
            const loggedIn = await auth?.login(email, password);
            if(loggedIn) {
                const redirectTo = (state as { from: string } | undefined)?.from ?? '/';
                navigate(redirectTo, { replace: true });
            } else {
                setMessage('ログインに失敗しました。');
            }
        } catch {
            setMessage('ログイン中にエラーが発生しました。');
        } finally {
            setSubmitting(false);
        }
    };
    return (
        <main>
            <h1>ログイン</h1>
            <form onSubmit={handleSubmit}>
                <div>
                    <label htmlFor='email'>メールアドレス</label>
                    <input type='email' id='email' name='email' required />
                </div>
                <div>
                    <label htmlFor='password'>パスワード</label>
                    <input type='password' id='password' name='password' required />
                </div>
                <button type='submit' disabled={submitting}>
                    ログイン
                </button>
            </form>
            {message && <p>{message}</p>}
        </main>
    );
}