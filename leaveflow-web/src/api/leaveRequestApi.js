import axiosInstance from './axiosInstance';

export async function applyLeave(request) {
  const response = await axiosInstance.post('/leave-requests', request);

  return response.data;
}

export async function getMyLeaveRequests() {
  const response = await axiosInstance.get('/leave-requests/me');

  return response.data;
}

export async function getTeamLeaveRequests() {
  const response = await axiosInstance.get('/leave-requests/team');

  return response.data;
}

export async function approveLeave(id) {
  await axiosInstance.patch(`/leave-requests/${id}/approve`);
}

export async function rejectLeave(id) {
  await axiosInstance.patch(`/leave-requests/${id}/reject`);
}
