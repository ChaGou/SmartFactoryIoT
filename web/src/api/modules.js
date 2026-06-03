import request from '@/utils/request'
import { createCrudApi } from './crud'

// ---------------- 认证 ----------------
export const authApi = {
  login: (data) => request.post('/BasicData/User/login', data),
  changePassword: (data) => request.post('/BasicData/User/changePassword', data)
}

// ---------------- 基础数据 ----------------
export const homeBaseApi = {
  ...createCrudApi('/BasicData/HomeBase/'),
  codes: () => request.get('/BasicData/HomeBase/codes')
}

export const plantApi = {
  ...createCrudApi('/BasicData/Plant/'),
  codes: (baseCode) => request.get('/BasicData/Plant/codes', { params: { baseCode } })
}

export const doorWayApi = {
  ...createCrudApi('/BasicData/DoorWay/'),
  codes: (plantCode) => request.get('/BasicData/DoorWay/codes', { params: { plantCode } })
}

export const factoryApi = {
  ...createCrudApi('/BasicData/Factory/'),
  codes: () => request.get('/BasicData/Factory/codes')
}

export const userApi = createCrudApi('/BasicData/User/')

// ---------------- 设备管理 ----------------
export const sensorApi = {
  ...createCrudApi('/Device/Sensor/'),
  changeStatus: (ids, status) =>
    request.post(`/Device/Sensor/changeStatus?status=${status}`, ids)
}
export const deviceApi = createCrudApi('/Device/Device/')
export const terminalApi = createCrudApi('/Device/Terminal/')
export const vehicleApi = createCrudApi('/Device/Vehicle/')

export const rfidApplyApi = {
  page: (data) => request.post('/Device/RFIDApply/page', data),
  create: (data) => request.post('/Device/RFIDApply/create', data),
  remove: (ids) => request.post('/Device/RFIDApply/delete', ids)
}

// ---------------- 数据统计 ----------------
export const materialBindApi = {
  page: (data) => request.post('/Statistics/MaterialBind/page', data),
  create: (data) => request.post('/Statistics/MaterialBind/create', data),
  update: (data) => request.post('/Statistics/MaterialBind/update', data),
  remove: (ids) => request.post('/Statistics/MaterialBind/delete', ids)
}
export const sensorReportApi = {
  page: (data) => request.post('/Statistics/SensorReport/page', data),
  create: (data) => request.post('/Statistics/SensorReport/create', data),
  update: (data) => request.post('/Statistics/SensorReport/update', data),
  remove: (ids) => request.post('/Statistics/SensorReport/delete', ids)
}

// ---------------- 日志管理 ----------------
export const rfidSensorLogApi = {
  page: (data) => request.post('/Log/RFIDSensor/page', data)
}
export const deviceExceptionLogApi = {
  page: (data) => request.post('/Log/DeviceException/page', data),
  process: (ids) => request.post('/Log/DeviceException/process', ids)
}
