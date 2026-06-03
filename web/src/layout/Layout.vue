<template>
  <el-container class="layout">
    <el-aside width="220px" class="aside">
      <div class="logo">智能产仓物联系统</div>
      <el-menu :default-active="route.path" router unique-opened background-color="#1f2d3d" text-color="#bfcbd9"
        active-text-color="#409eff">
        <el-menu-item index="/dashboard"><el-icon><HomeFilled /></el-icon><span>首页</span></el-menu-item>

        <el-sub-menu index="base">
          <template #title><el-icon><Files /></el-icon><span>基础数据</span></template>
          <el-menu-item index="/base/homebase">基地管理</el-menu-item>
          <el-menu-item index="/base/plant">厂房管理</el-menu-item>
          <el-menu-item index="/base/doorway">门洞管理</el-menu-item>
          <el-menu-item index="/base/factory">工厂管理</el-menu-item>
          <el-menu-item index="/base/user">用户管理</el-menu-item>
        </el-sub-menu>

        <el-sub-menu index="device">
          <template #title><el-icon><Cpu /></el-icon><span>设备管理</span></template>
          <el-menu-item index="/device/sensor">读卡器管理</el-menu-item>
          <el-menu-item index="/device/device">三色灯、电视等</el-menu-item>
          <el-menu-item index="/device/terminal">自动终端绑定</el-menu-item>
          <el-menu-item index="/device/vehicle">包材载具管理</el-menu-item>
          <el-menu-item index="/device/rfidapply">RFID标签打印</el-menu-item>
        </el-sub-menu>

        <el-sub-menu index="stat">
          <template #title><el-icon><DataLine /></el-icon><span>数据统计</span></template>
          <el-menu-item index="/stat/materialbind">物料绑定数据</el-menu-item>
          <el-menu-item index="/stat/sensorreport">读卡器上报数据</el-menu-item>
        </el-sub-menu>

        <el-sub-menu index="log">
          <template #title><el-icon><Document /></el-icon><span>日志管理</span></template>
          <el-menu-item index="/log/rfidsensor">RFID标签感应日志</el-menu-item>
          <el-menu-item index="/log/deviceexception">设备异常日志</el-menu-item>
        </el-sub-menu>
      </el-menu>
    </el-aside>

    <el-container>
      <el-header class="header">
        <span class="title">{{ route.meta.title || '' }}</span>
        <el-dropdown @command="onCommand">
          <span class="user">{{ auth.realName || auth.userName }}<el-icon><ArrowDown /></el-icon></span>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item command="logout">退出登录</el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </el-header>
      <el-main>
        <router-view />
      </el-main>
    </el-container>
  </el-container>
</template>

<script setup>
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/store/auth'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()

function onCommand(cmd) {
  if (cmd === 'logout') {
    auth.logout()
    router.push('/login')
  }
}
</script>

<style scoped>
.layout { height: 100vh; }
.aside { background: #1f2d3d; }
.logo { height: 56px; line-height: 56px; color: #fff; text-align: center; font-size: 16px; font-weight: 600; }
.header { display: flex; align-items: center; justify-content: space-between; border-bottom: 1px solid #eee; background: #fff; }
.header .title { font-size: 16px; font-weight: 600; }
.user { cursor: pointer; display: flex; align-items: center; gap: 4px; }
</style>
