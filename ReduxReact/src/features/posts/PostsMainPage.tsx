import React, { useEffect } from 'react'
import { useAppDispatch, useAppSelector } from '@/app/hooks'
import { fetchPosts, selectPostsStatus } from './postsSlice'
import { AddPostForm } from './AddPostForm'
import { PostsList } from './PostsList'

export const PostsMainPage = () => {
  const dispatch = useAppDispatch()
  const status = useAppSelector(selectPostsStatus)

  
  useEffect(() => {
    if (status === 'idle') {
      dispatch(fetchPosts())
    }
  }, [status, dispatch])

  return (
    <section className="posts-main-page">
      <h1>Posts</h1>
      <AddPostForm />
      <PostsList /> 
    </section>
  )
}