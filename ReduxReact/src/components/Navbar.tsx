import React from 'react'
import { Link } from 'react-router-dom'

import { useAppDispatch, useAppSelector } from '@/app/hooks'


export const Navbar = () => {
  return (
    <nav>
      <section>
        <h1 style={{ margin: 0, fontSize: '1.5rem' }}>
          <a
            href="/"
            style={{
              textDecoration: 'none',
              color: 'inherit',
              backgroundColor: 'transparent',
              padding: 0,
              margin: 0,
              display: 'inline',
            }}
          >
            Redux Essentials Example
          </a>
        </h1>

        <div className="navContent">
          <div className="navLinks">
            <Link to="/">Posts</Link>
          </div>
        </div>
      </section>
    </nav>
  )
}