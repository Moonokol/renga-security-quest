/*
 * This file is part of Renga COM SDK.
 *
 * Copyright Renga Software LLC, 2025. All rights reserved.
 *
 * RENGA SOFTWARE LLC PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
 * RENGA SOFTWARE LLC DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
 * UNINTERRUPTED OR ERROR FREE.
 */

#pragma once


#include <cstdint>

namespace Renga
{
  namespace Utils
  {
   /*!
   \brief Packs a \ref Color into a 32‑bit integer.
   \param color \ref Color 
   \return int representing of \ref Color.
   */
    inline int ColorToInt(const Renga::Color& color)
    {
      uint8_t r = static_cast<uint8_t>(color.Red);
      uint8_t g = static_cast<uint8_t>(color.Green);
      uint8_t b = static_cast<uint8_t>(color.Blue);
      uint8_t a = static_cast<uint8_t>(color.Alpha);

      uint32_t value = static_cast<uint32_t>(b | (g << 8) | (r << 16) | (a << 24));
      return static_cast<int>(value);
    }

    /*!
    \brief Unpacks a 32‑bit integer into a \ref Color.
    \param value int representing of \ref Color.
    \return \ref Color reconstructed from the int.
    */
    inline Renga::Color IntToColor(int value)
    {
      uint32_t u = static_cast<uint32_t>(value);

      uint8_t b = static_cast<uint8_t>(u & 0xFF);
      uint8_t g = static_cast<uint8_t>((u >> 8) & 0xFF);
      uint8_t r = static_cast<uint8_t>((u >> 16) & 0xFF);
      uint8_t a = static_cast<uint8_t>((u >> 24) & 0xFF);

      return Renga::Color{
          static_cast<uint16_t>(r),
          static_cast<uint16_t>(g),
          static_cast<uint16_t>(b),
          static_cast<uint16_t>(a)};
    }
  }
}