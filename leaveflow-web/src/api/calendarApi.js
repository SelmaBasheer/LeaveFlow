import axiosInstance from './axiosInstance';

export async function getCalendarLeaves(year, month) {
    const response = await axiosInstance.get('/calendar/leaves', {
        params: { year, month },
    });
    return response.data;
}