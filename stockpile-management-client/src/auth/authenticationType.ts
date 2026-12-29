
export type AuthenticationType = {
    user: LoggedinUser|null,
    authenticated: boolean,
    checking: boolean,
    login: (email: string, password: string) => Promise<boolean>,
    logout: () => Promise<boolean>,
    check: () => Promise<boolean>,
}
export type LoggedinUser = {
    id: number,
    userName: string,
    email: string, 
};