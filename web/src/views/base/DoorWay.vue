<template>
  <div class="page-container">
    <el-form :inline="true" :model="query" class="search-bar">
      <el-form-item label="厂房">
        <el-select v-model="query.plantCode" clearable filterable placeholder="全部厂房" style="width: 180px">
          <el-option v-for="p in plantList" :key="p.code" :label="p.name" :value="p.code" />
        </el-select>
      </el-form-item>
      <el-form-item label="是否启用">
        <el-select v-model="query.isEnable" clearable placeholder="全部" style="width: 120px">
          <el-option v-for="o in enableOptions" :key="String(o.value)" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
      </el-form-item>
    </el-form>

    <div class="table-toolbar"><el-button type="primary" @click="openForm()">新增</el-button></div>

    <el-table :data="list" v-loading="loading" border stripe>
      <el-table-column type="index" label="#" width="50" />
      <el-table-column prop="plantCode" label="厂房代码" />
      <el-table-column prop="doorWayCode" label="门洞代码" />
      <el-table-column prop="doorWayName" label="门洞名称" />
      <el-table-column label="是否启用" width="90">
        <template #default="{ row }"><el-tag :type="row.isEnable ? 'success' : 'info'">{{ row.isEnable ? '启用' : '禁用' }}</el-tag></template>
      </el-table-column>
      <el-table-column prop="createdUserName" label="创建人" width="100" />
      <el-table-column prop="createdTime" label="创建时间" width="160" />
      <el-table-column prop="updatedUserName" label="更新人" width="100" />
      <el-table-column prop="updatedTime" label="更新时间" width="160" />
      <el-table-column label="操作" width="220" fixed="right">
        <template #default="{ row }">
          <el-button link type="primary" @click="openForm(row)">编辑</el-button>
          <el-button link :type="row.isEnable ? 'warning' : 'success'" @click="handleEnable(row, !row.isEnable)">{{ row.isEnable ? '禁用' : '启用' }}</el-button>
          <el-button link type="danger" @click="handleDelete(row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination-bar">
      <el-pagination background layout="total, sizes, prev, pager, next" :total="total"
        :current-page="pageNo" :page-size="pageSize" :page-sizes="[10, 20, 50, 100]"
        @current-change="onPageChange" @size-change="onSizeChange" />
    </div>

    <el-dialog v-model="dialogVisible" :title="form.id ? '编辑门洞' : '新增门洞'" width="480px">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="90px">
        <el-form-item label="所属基地" prop="baseCode">
          <el-select v-model="form.baseCode" placeholder="请选择基地" style="width: 100%" @change="onBaseChange">
            <el-option v-for="b in baseList" :key="b.code" :label="b.name" :value="b.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="所属厂房" prop="plantCode">
          <el-select v-model="form.plantCode" placeholder="请选择厂房" style="width: 100%">
            <el-option v-for="p in formPlantList" :key="p.code" :label="p.name" :value="p.code" />
          </el-select>
        </el-form-item>
        <el-form-item label="门洞代码" prop="doorWayCode"><el-input v-model="form.doorWayCode" /></el-form-item>
        <el-form-item label="门洞名称" prop="doorWayName"><el-input v-model="form.doorWayName" /></el-form-item>
        <el-form-item label="描述"><el-input v-model="form.description" type="textarea" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitForm">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { doorWayApi, plantApi, homeBaseApi } from '@/api/modules'
import { useCrud } from '@/composables/useCrud'
import { enableOptions } from '@/utils/enums'

const { loading, list, total, pageNo, pageSize, query, load, search, reset, onPageChange, onSizeChange, handleDelete, handleEnable } =
  useCrud(doorWayApi, { plantCode: '', isEnable: null })

const plantList = ref([])
const baseList = ref([])
const formPlantList = ref([])
const dialogVisible = ref(false)
const formRef = ref()
const form = ref({})
const rules = {
  baseCode: [{ required: true, message: '请选择基地', trigger: 'change' }],
  plantCode: [{ required: true, message: '请选择厂房', trigger: 'change' }],
  doorWayCode: [{ required: true, message: '请输入门洞代码', trigger: 'blur' }],
  doorWayName: [{ required: true, message: '请输入门洞名称', trigger: 'blur' }]
}

async function onBaseChange(code) {
  form.value.plantCode = ''
  formPlantList.value = await plantApi.codes(code)
}

async function openForm(row) {
  form.value = row ? { ...row } : { baseCode: '', plantCode: '', doorWayCode: '', doorWayName: '', description: '' }
  formPlantList.value = form.value.baseCode ? await plantApi.codes(form.value.baseCode) : []
  dialogVisible.value = true
}

async function submitForm() {
  await formRef.value.validate()
  if (form.value.id) await doorWayApi.update(form.value)
  else await doorWayApi.create(form.value)
  ElMessage.success('保存成功')
  dialogVisible.value = false
  load()
}

onMounted(async () => {
  load()
  plantList.value = await plantApi.codes()
  baseList.value = await homeBaseApi.codes()
})
</script>
