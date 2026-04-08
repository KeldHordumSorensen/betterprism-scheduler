import axios from 'axios';

const schedulerservice = axios.create({
    baseURL: process.env.VUE_APP_SCHEDULER_API,
    timeout: 8000,
});

schedulerservice.defaults.baseURL = "http://RpaApp01:9000/api/";

export default schedulerservice;