import {
  createContext,
  useCallback,
  useContext,
  useMemo,
  useState,
  type ReactNode,
} from 'react';
import * as authApi from '../services/auth';

interface AuthState {
  userId: string;
  email: string;
  accessToken: string;
  creditsRemaining: number;
}

interface AuthContextValue {
  user: AuthState | null;
  login: (email: string, password: string) => Promise<void>;
  register: (email: string, password: string) => Promise<void>;
  logout: () => void;
  updateCredits: (credits: number) => void;
}

const STORAGE_KEY = 'imagine-stories-auth';

const AuthContext = createContext<AuthContextValue | null>(null);

function loadStoredAuth(): AuthState | null {
  const raw = localStorage.getItem(STORAGE_KEY);
  if (!raw) return null;
  try {
    return JSON.parse(raw) as AuthState;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthState | null>(loadStoredAuth);

  const persist = useCallback((state: AuthState | null) => {
    setUser(state);
    if (state) {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
    } else {
      localStorage.removeItem(STORAGE_KEY);
    }
  }, []);

  const login = useCallback(async (email: string, password: string) => {
    const result = await authApi.login(email, password);
    persist({
      userId: result.userId,
      email: result.email,
      accessToken: result.accessToken,
      creditsRemaining: result.creditsRemaining,
    });
  }, [persist]);

  const register = useCallback(async (email: string, password: string) => {
    const result = await authApi.register(email, password);
    persist({
      userId: result.userId,
      email: result.email,
      accessToken: result.accessToken,
      creditsRemaining: result.creditsRemaining,
    });
  }, [persist]);

  const logout = useCallback(() => persist(null), [persist]);

  const updateCredits = useCallback((credits: number) => {
    setUser((prev) => {
      if (!prev) return prev;
      const next = { ...prev, creditsRemaining: credits };
      localStorage.setItem(STORAGE_KEY, JSON.stringify(next));
      return next;
    });
  }, []);

  const value = useMemo(
    () => ({ user, login, register, logout, updateCredits }),
    [user, login, register, logout, updateCredits],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
}