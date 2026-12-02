import { useEffect, useState } from 'react';
import AuthContext from './AuthContext';
import keycloak from '../auth/keycloak';

let initializationPromise;

function initializeKeycloak() {
  if (!initializationPromise) {
    initializationPromise = keycloak.init({
      onLoad: 'login-required',
      pkceMethod: 'S256',
      checkLoginIframe: false,
    });
  }

  return initializationPromise;
}

export default function AuthProvider({ children }) {
  const [authState, setAuthState] = useState({
    initialized: false,
    isAuthenticated: false,
    user: null,
    error: null,
  });

  useEffect(() => {
    let active = true;

    initializeKeycloak()
      .then((authenticated) => {
        if (!active) return;

        setAuthState({
          initialized: true,
          isAuthenticated: authenticated,
          user: authenticated ? keycloak.tokenParsed : null,
          error: null,
        });
      })
      .catch((error) => {
        if (!active) return;

        console.error('Authentication initialization failed:', error);

        setAuthState({
          initialized: true,
          isAuthenticated: false,
          user: null,
          error: 'Unable to connect to the authentication server.',
        });
      });

    return () => {
      active = false;
    };
  }, []);

  const login = () => keycloak.login();

  const logout = () =>
    keycloak.logout({
      redirectUri: window.location.origin,
    });

  const hasRole = (role) => keycloak.hasRealmRole(role);

  return (
    <AuthContext.Provider
      value={{
        ...authState,
        login,
        logout,
        hasRole,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}
