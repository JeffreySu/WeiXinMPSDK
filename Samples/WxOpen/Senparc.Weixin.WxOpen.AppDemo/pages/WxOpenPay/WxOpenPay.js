Page({
  data: {
    products: [],
    order: null,
    loading: false
  },

  onLoad: function () {
    this.loadProducts()
  },

  loadProducts: function () {
    var that = this
    wx.request({
      url: wx.getStorageSync('domainName') + '/WxOpenPay/ProductsList',
      success: function (res) {
        if (res.data && res.data.success) {
          that.setData({ products: res.data.products })
        } else {
          that.showError((res.data && res.data.message) || '商品加载失败')
        }
      },
      fail: function () {
        that.showError('商品加载失败，请检查服务器地址')
      }
    })
  },

  pay: function (event) {
    var that = this
    var productId = event.currentTarget.dataset.productId
    that.ensureLogin(function (sessionId) {
      that.setData({ loading: true })
      wx.request({
        url: wx.getStorageSync('domainName') + '/WxOpenPay/Create',
        method: 'POST',
        header: { 'content-type': 'application/json' },
        data: {
          sessionId: sessionId,
          productId: productId
        },
        success: function (res) {
          if (!res.data || !res.data.success) {
            that.showError((res.data && res.data.message) || '创建支付订单失败')
            return
          }

          var payData = res.data
          wx.requestPayment({
            timeStamp: payData.timeStamp,
            nonceStr: payData.nonceStr,
            package: payData.package,
            signType: payData.signType,
            paySign: payData.paySign,
            success: function () {
              that.queryOrderBySession(sessionId, payData.orderNo, '支付已完成，正在确认订单状态')
            },
            fail: function (paymentError) {
              if (paymentError && paymentError.errMsg && paymentError.errMsg.indexOf('cancel') >= 0) {
                wx.showToast({ title: '已取消支付', icon: 'none' })
              } else {
                that.showError('支付未完成，请稍后查询订单')
              }
            }
          })
        },
        fail: function () {
          that.showError('创建支付订单失败')
        },
        complete: function () {
          that.setData({ loading: false })
        }
      })
    })
  },

  queryOrder: function (event) {
    var that = this
    var orderNo = event.currentTarget.dataset.orderNo
    that.ensureLogin(function (sessionId) {
      that.queryOrderBySession(sessionId, orderNo, '')
    })
  },

  queryOrderBySession: function (sessionId, orderNo, message) {
    var that = this
    wx.request({
      url: wx.getStorageSync('domainName') + '/WxOpenPay/Query',
      data: { sessionId: sessionId, orderNo: orderNo },
      success: function (res) {
        if (!res.data || !res.data.success) {
          that.showError((res.data && res.data.message) || '订单查询失败')
          return
        }

        that.setData({ order: res.data.order })
        if (message) {
          wx.showToast({ title: message, icon: 'none' })
        }
      },
      fail: function () {
        that.showError('订单查询失败')
      }
    })
  },

  refund: function (event) {
    var that = this
    var orderNo = event.currentTarget.dataset.orderNo
    wx.showModal({
      title: '确认退款',
      content: '将按原支付金额申请全额退款，是否继续？',
      success: function (modalResult) {
        if (!modalResult.confirm) {
          return
        }

        that.ensureLogin(function (sessionId) {
          wx.request({
            url: wx.getStorageSync('domainName') + '/WxOpenPay/Refund',
            method: 'POST',
            header: { 'content-type': 'application/json' },
            data: { sessionId: sessionId, orderNo: orderNo },
            success: function (res) {
              if (!res.data || !res.data.success) {
                that.showError((res.data && res.data.message) || '退款申请失败')
                return
              }

              that.setData({ order: res.data.order })
              wx.showToast({ title: '退款请求已提交', icon: 'none' })
            },
            fail: function () {
              that.showError('退款申请失败')
            }
          })
        })
      }
    })
  },

  ensureLogin: function (callback) {
    var sessionId = wx.getStorageSync('sessionId')
    if (sessionId) {
      callback(sessionId)
      return
    }

    wx.login({
      success: function (loginResult) {
        wx.request({
          url: wx.getStorageSync('domainName') + '/WxOpen/OnLogin',
          method: 'POST',
          header: { 'content-type': 'application/x-www-form-urlencoded' },
          data: { code: loginResult.code },
          success: function (res) {
            if (res.data && res.data.success && res.data.sessionId) {
              wx.setStorageSync('sessionId', res.data.sessionId)
              callback(res.data.sessionId)
            } else {
              wx.showModal({ title: '需要登录', content: (res.data && res.data.msg) || '小程序登录失败。', showCancel: false })
            }
          },
          fail: function () { wx.showModal({ title: '需要登录', content: '小程序登录失败。', showCancel: false }) }
        })
      },
      fail: function () { wx.showModal({ title: '需要登录', content: '无法获取小程序登录凭证。', showCancel: false }) }
    })
  },

  showError: function (message) {
    wx.showToast({
      title: message,
      icon: 'none'
    })
  }
})
