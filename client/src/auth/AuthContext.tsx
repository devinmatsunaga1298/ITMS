// src/auth/AuthContext.tsx
import { createContext, useContext, useState, ReactNode } from "react";
import { api } from "../api/client";

interface AuthCtx { token: string | null; login: (u: string, p: string) => Promise<void>; logout: () => void; }
const Ctx = createContext<AuthCtx>(null!);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(localStorage.getItem("itms_token"));

  async function login(username: string, password: string) {
    const { data } = await api.post("/auth/login", { username, password });
    localStorage.setItem("itms_token", data.token);
    setToken(data.token);
  }
  function logout() { localStorage.removeItem("itms_token"); setToken(null); }

  return <Ctx.Provider value={{ token, login, logout }}>{children}</Ctx.Provider>;
}
export const useAuth = () => useContext(Ctx);