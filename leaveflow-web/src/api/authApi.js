import axiosInstance from './axiosInstance';

export async function login(email, password) {
    const response = await axiosInstance.post('/auth/login', { email, password });
    return response.data;
}

export async function changePassword(currentPassword, newPassword) {
    await axiosInstance.post('/auth/change-password', { currentPassword, newPassword });
}

export async function setPassword({ email, token, newPassword }) {
    await axiosInstance.post('/auth/set-password', { email, token, newPassword });
}