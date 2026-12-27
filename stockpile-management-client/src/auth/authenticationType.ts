
export type AuthenticationType = {
    loggedinUser: LoggedinUser|null,
    login: (email: string, password: string) => Promise<void>,
    logout: () => Promise<void>,
    check: () => Promise<void>,
}
export type LoggedinUser = {
    id: number,
    userName: string,
    email: string, 
};