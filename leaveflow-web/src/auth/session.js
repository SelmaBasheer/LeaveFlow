const STORAGE_KEY = 'leaveflow.session';

export function storeSession(session) {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
}

export function clearSession() {
    localStorage.removeItem(STORAGE_KEY);
}

export function getStoredSession() {
    try {
        const raw = localStorage.getItem(STORAGE_KEY);
        if (!raw) return null;

        const session = JSON.parse(raw);
        if (new Date(session.expiresAtUtc) <= new Date()) {
            clearSession();
            return null;
        }

        return session;
    } catch {
        clearSession();
        return null;
    }
}

export function getAccessToken() {
    return getStoredSession()?.accessToken ?? null;
}