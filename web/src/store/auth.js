import { defineStore } from 'pinia'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem('access-token') || '',
    userId: Number(localStorage.getItem('user-id') || 0),
    userName: localStorage.getItem('user-name') || '',
    realName: localStorage.getItem('real-name') || ''
  }),
  getters: {
    isLogin: (state) => !!state.token
  },
  actions: {
    setLogin(data) {
      this.token = data.token
      this.userId = data.userId
      this.userName = data.userName
      this.realName = data.realName
      localStorage.setItem('access-token', data.token)
      localStorage.setItem('user-id', data.userId)
      localStorage.setItem('user-name', data.userName)
      localStorage.setItem('real-name', data.realName || '')
    },
    logout() {
      this.token = ''
      this.userId = 0
      this.userName = ''
      this.realName = ''
      localStorage.removeItem('access-token')
      localStorage.removeItem('user-id')
      localStorage.removeItem('user-name')
      localStorage.removeItem('real-name')
    }
  }
})
