import axiosInstance from './axiosInstance';

export async function getLeaveTypes() {
  const response = await axiosInstance.get('/leave-types');

  return response.data;
}
