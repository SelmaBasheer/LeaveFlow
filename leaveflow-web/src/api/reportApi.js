import axiosInstance from './axiosInstance';

export async function getMyLeaveReport() {
  const response = await axiosInstance.get('/reports/leaves/me');

  return response.data;
}

export async function getTeamLeaveReport() {
  const response = await axiosInstance.get('/reports/leaves/team');

  return response.data;
}
