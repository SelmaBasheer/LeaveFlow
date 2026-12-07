import axiosInstance from './axiosInstance';

export async function getMyLeaveBalances() {
    const response = await axiosInstance.get('/leave-balances/me');
    return response.data;
}