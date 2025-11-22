import { createRouter, createWebHistory } from 'vue-router'
import LoginForm from './components/LoginForm.vue'
import MainPage from './components/MainPage.vue'
import SignUp from './components/SignUp.vue'
import Profile from './components/Profile.vue'
import Feed from './components/Feed.vue'

const router = createRouter({
    linkActiveClass: 'is-active',
    history: createWebHistory(),
    routes: [
        {
            path: '/',
            redirect: '/MainPage'
        },
        {
            path: '/Login',
            name: 'Login',
            component: LoginForm,
        },
        {
            path: '/MainPage',
            name: 'MainPage',
            component: MainPage,
        },
        {
            path: '/SignUp',
            name: 'SignUp',
            component: SignUp,
        },
        {
            path: '/Profile/:username',
            name: 'Profile',
            component: Profile,
            props: true
        },
        {
            path: '/Feed',
            name: 'Feed',
            component: Feed,
        }
    ]
})

export default router
