import { useCallback, useMemo, useState } from 'react';
import AuthContext from './AuthContext';
import { changePassword as changePasswordRequest, login as loginRequest } from '../api/authApi';
import { clearSession, getStoredSession, storeSession } from '../auth/session';

export default function AuthProvider({ children }) {
  const [session, setSession] = useState(() => getStoredSession());

  const login = useCallback(async (email, password) => {
    const result = await loginRequest(email, password);
    storeSession(result);
    setSession(result);
    return result;
  }, []);

  const logout = useCallback(() => {
    clearSession();
    setSession(null);
  }, []);

  const changePassword = useCallback(
    async (currentPassword, newPassword) => {
      await changePasswordRequest(currentPassword, newPassword);

      const updated = { ...session, mustChangePassword: false };
      storeSession(updated);
      setSession(updated);
    },
    [session],
  );

  const value = useMemo(
    () => ({
      isAuthenticated: Boolean(session),
      user: session,
      mustChangePassword: Boolean(session?.mustChangePassword),
      login,
      logout,
      changePassword,
      hasRole: (role) => session?.role === role,
    }),
    [session, login, logout, changePassword],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}