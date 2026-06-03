import { createRouter, createWebHistory } from 'vue-router'

const Layout = () => import('@/layout/Layout.vue')

const routes = [
  { path: '/login', name: 'login', component: () => import('@/views/login/index.vue'), meta: { public: true } },
  {
    path: '/',
    component: Layout,
    redirect: '/dashboard',
    children: [
      { path: 'dashboard', name: 'dashboard', component: () => import('@/views/dashboard/index.vue'), meta: { title: '首页' } },

      // 基础数据
      { path: 'base/homebase', component: () => import('@/views/base/HomeBase.vue'), meta: { title: '基地管理' } },
      { path: 'base/plant', component: () => import('@/views/base/Plant.vue'), meta: { title: '厂房管理' } },
      { path: 'base/doorway', component: () => import('@/views/base/DoorWay.vue'), meta: { title: '门洞管理' } },
      { path: 'base/factory', component: () => import('@/views/base/Factory.vue'), meta: { title: '工厂管理' } },
      { path: 'base/user', component: () => import('@/views/base/User.vue'), meta: { title: '用户管理' } },

      // 设备管理
      { path: 'device/sensor', component: () => import('@/views/device/Sensor.vue'), meta: { title: '读卡器管理' } },
      { path: 'device/device', component: () => import('@/views/device/Device.vue'), meta: { title: '三色灯、电视等' } },
      { path: 'device/terminal', component: () => import('@/views/device/Terminal.vue'), meta: { title: '自动终端绑定' } },
      { path: 'device/vehicle', component: () => import('@/views/device/Vehicle.vue'), meta: { title: '包材载具管理' } },
      { path: 'device/rfidapply', component: () => import('@/views/device/RFIDApply.vue'), meta: { title: 'RFID标签打印' } },

      // 数据统计
      { path: 'stat/materialbind', component: () => import('@/views/stat/MaterialBind.vue'), meta: { title: '物料绑定数据' } },
      { path: 'stat/sensorreport', component: () => import('@/views/stat/SensorReport.vue'), meta: { title: '读卡器上报数据' } },

      // 日志管理
      { path: 'log/rfidsensor', component: () => import('@/views/log/RFIDSensorLog.vue'), meta: { title: 'RFID标签感应日志' } },
      { path: 'log/deviceexception', component: () => import('@/views/log/DeviceExceptionLog.vue'), meta: { title: '设备异常日志' } }
    ]
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, from, next) => {
  const token = localStorage.getItem('access-token')
  if (to.meta.public) return next()
  if (!token) return next('/login')
  next()
})

export default router
