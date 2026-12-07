import axiosInstance from './axiosInstance';

export async function getEmployees() {
    const response = await axiosInstance.get('/admin/employees');
    return response.data;
}

export async function registerEmployee(request) {
    const response = await axiosInstance.post('/admin/employees', request);
    return response.data;
}

export async function resetEmployeePassword(id) {
    const response = await axiosInstance.post(`/admin/employees/${id}/reset-password`);
    return response.data;
}