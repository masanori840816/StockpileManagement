
export type AuthenticationType = {
    user: LoggedinUser|null,
    authenticated: boolean,
    checking: boolean,
    login: (email: string, password: string) => Promise<boolean>,
    logout: () => Promise<void>,
    check: () => Promise<void>,
}
export type LoggedinUser = {
    id: number,
    userName: string,
    email: string, 
};