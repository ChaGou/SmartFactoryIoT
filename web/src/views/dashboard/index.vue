<template>
  <div class="page-container">
    <el-row :gutter="16">
      <el-col :span="6" v-for="card in cards" :key="card.title">
        <el-card>
          <div class="card-body">
            <el-icon class="card-icon" :style="{ background: card.color }"><component :is="card.icon" /></el-icon>
            <div>
              <div class="card-title">{{ card.title }}</div>
              <div class="card-desc">{{ card.desc }}</div>
            </div>
          </div>
        </el-card>
      </el-col>
    </el-row>
    <el-card style="margin-top: 16px">
      <h3>欢迎使用智能产仓物联系统</h3>
      <p>本系统对接 RFID 读卡器、自动终端、镭雕机、MES、WMS，提供基础数据、设备管理、数据统计与日志管理四大模块。</p>
      <p style="color:#999">技术栈：.NET 8 + Furion + PostgreSQL + Vue3 + Element Plus</p>
    </el-card>
  </div>
</template>

<script setup>
const cards = [
  { title: '基础数据', desc: '基地/厂房/门洞/工厂/用户', color: '#409eff', icon: 'Files' },
  { title: '设备管理', desc: '读卡器/终端/载具/标签打印', color: '#67c23a', icon: 'Cpu' },
  { title: '数据统计', desc: '物料绑定/读卡器上报', color: '#e6a23c', icon: 'DataLine' },
  { title: '日志管理', desc: 'RFID感应/设备异常', color: '#f56c6c', icon: 'Document' }
]
</script>

<style scoped>
.card-body { display: flex; align-items: center; gap: 14px; }
.card-icon { width: 48px; height: 48px; border-radius: 8px; color: #fff; font-size: 24px; }
.card-title { font-size: 16px; font-weight: 600; }
.card-desc { color: #999; font-size: 12px; }
</style>
