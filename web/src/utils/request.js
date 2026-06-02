import axios from 'axios'
import { ElMessage } from 'element-plus'
import router from '@/router'

// 后端经由 Vite 代理 /api -> http://localhost:5066
const service = axios.create({
  baseURL: '/api',
  timeout: 30000
})

// 请求拦截：附带 JWT
service.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('access-token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => Promise.reject(error)
)

// 响应拦截：解包 Furion 统一返回结构 { statusCode, data, succeeded, errors }
service.interceptors.response.use(
  (response) => {
    // 刷新 token
    const newToken = response.headers['access-token']
    if (newToken) localStorage.setItem('access-token', newToken)

    const res = response.data
    // 兼容统一返回格式
    if (res && typeof res === 'object' && 'succeeded' in res) {
      if (res.succeeded) {
        return res.data
      }
      const msg = res.errors || '操作失败'
      ElMessage.error(typeof msg === 'string' ? msg : JSON.stringify(msg))
      return Promise.reject(new Error(msg))
    }
    return res
  },
  (error) => {
    const status = error.response?.status
    if (status === 401) {
      ElMessage.error('登录已过期，请重新登录')
      localStorage.removeItem('access-token')
      router.push('/login')
    } else {
      const data = error.response?.data
      const msg = data?.errors || error.message || '请求异常'
      ElMessage.error(typeof msg === 'string' ? msg : '请求异常')
    }
    return Promise.reject(error)
  }
)

export default service
