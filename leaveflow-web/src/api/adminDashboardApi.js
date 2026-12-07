import axiosInstance from './axiosInstance';

export async function getAdminDashboard() {
    const response = await axiosInstance.get('/admin/dashboard');
    return response.data;
}