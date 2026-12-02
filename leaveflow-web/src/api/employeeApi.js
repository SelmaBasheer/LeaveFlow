import axiosInstance from './axiosInstance';

export async function getCurrentEmployee() {
  const response = await axiosInstance.get('/employees/me');

  return response.data;
}

export async function getTeamMembers() {
  const response = await axiosInstance.get('/employees/team');

  return response.data;
}
