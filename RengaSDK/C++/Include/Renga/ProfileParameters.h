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


namespace Renga
{
  namespace ProfileParameters
  { 
    namespace EllipseParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */
      
      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */
      
      /** \addtogroup EllipseParameters Ellipse profile parameters
      *  @{
      */

      /*!
      \brief Depth.
      */
      const GUID Depth = {0xebbee30a, 0xb521, 0x4abe, {0xab, 0x1d, 0xaf, 0xc5, 0xdc, 0x63, 0xee, 0xa9}};

      /*!
      \brief Width.
      */
      const GUID Width = {0x31907aa2, 0xd5f6, 0x4261, {0x9a, 0xf2, 0x89, 0xc2, 0xdf, 0x93, 0x45, 0xd0}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace RectangleParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup RectangleParameters Rectangle profile parameters
      *  @{
      */

      /*!
      \brief Height.
      */
      const GUID Height = {0xc7d26a7c, 0xe516, 0x4ae4, {0xa5, 0x86, 0x20, 0xf4, 0x6b, 0x67, 0xfb, 0x7f}};

      /*!
      \brief Width.
      */
      const GUID Width = {0x31907aa2, 0xd5f6, 0x4261, {0x9a, 0xf2, 0x89, 0xc2, 0xdf, 0x93, 0x45, 0xd0}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace IShapeParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup IShapeParameters I-Shape profile parameters
      *  @{
      */

      /*!
      \brief Depth.
      */
      const GUID Depth = {0xebbee30a, 0xb521, 0x4abe, {0xab, 0x1d, 0xaf, 0xc5, 0xdc, 0x63, 0xee, 0xa9}};

      /*!
      \brief Fillet radius.
      */
      const GUID FilletRadius = {0xbc834358, 0x43ba, 0x42d2, {0x9e, 0x5d, 0x26, 0xee, 0x11, 0x7a, 0x60, 0x49}};

      /*!
      \brief Flange thickness.
      */
      const GUID FlangeThickness = {0x7017a292, 0xed07, 0x495d, {0xa8, 0x01, 0xcd, 0x3b, 0xf7, 0xb9, 0xd3, 0x28}};

      /*!
      \brief Web thickness.
      */
      const GUID WebThickness = {0x7656ab1a, 0xab27, 0x48e3, {0x99, 0x46, 0x21, 0x7f, 0x0e, 0x94, 0x19, 0x17}};

      /*!
      \brief Width.
      */
      const GUID Width = {0x31907aa2, 0xd5f6, 0x4261, {0x9a, 0xf2, 0x89, 0xc2, 0xdf, 0x93, 0x45, 0xd0}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace TShapeParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup TShapeParameters T-Shape profile parameters
      *  @{
      */

      /*!
      \brief Depth.
      */
      const GUID Depth = {0xebbee30a, 0xb521, 0x4abe, {0xab, 0x1d, 0xaf, 0xc5, 0xdc, 0x63, 0xee, 0xa9}};

      /*!
      \brief Fillet radius.
      */
      const GUID FilletRadius = {0xbc834358, 0x43ba, 0x42d2, {0x9e, 0x5d, 0x26, 0xee, 0x11, 0x7a, 0x60, 0x49}};

      /*!
      \brief Flange edge radius.
      */
      const GUID FlangeEdgeRadius = {0x6acad547, 0x5f50, 0x4d78, {0x9f, 0x88, 0xd0, 0x03, 0x45, 0x16, 0x96, 0x13}};

      /*!
      \brief Flange slope.
      */
      const GUID FlangeSlope = {0xebe13d76, 0x1ae1, 0x4aa8, {0xac, 0xd7, 0x99, 0x09, 0x1a, 0x1c, 0x03, 0xf7}};

      /*!
      \brief Flange thickness.
      */
      const GUID FlangeThickness = {0x7017a292, 0xed07, 0x495d, {0xa8, 0x01, 0xcd, 0x3b, 0xf7, 0xb9, 0xd3, 0x28}};

      /*!
      \brief Flange width.
      */
      const GUID FlangeWidth = {0xde19484f, 0xb3ac, 0x4367, {0x8c, 0x41, 0xa9, 0xca, 0x74, 0x4e, 0xbd, 0xbf}};

      /*!
      \brief Web edge radius.
      */
      const GUID WebEdgeRadius = {0xc8274173, 0xbff4, 0x4587, {0xad, 0x84, 0x81, 0xc5, 0x1b, 0x3e, 0x8b, 0x9a}};

      /*!
      \brief Web slope.
      */
      const GUID WebSlope = {0xe02a34eb, 0xde8e, 0x4ca5, {0x8d, 0xb8, 0xc6, 0x50, 0xee, 0xec, 0x66, 0x25}};

      /*!
      \brief Web thickness.
      */
      const GUID WebThickness = {0x7656ab1a, 0xab27, 0x48e3, {0x99, 0x46, 0x21, 0x7f, 0x0e, 0x94, 0x19, 0x17}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace UShapeParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup UShapeParameters U-Shape profile parameters
      *  @{
      */

      /*!
      \brief Depth.
      */
      const GUID Depth = {0xebbee30a, 0xb521, 0x4abe, {0xab, 0x1d, 0xaf, 0xc5, 0xdc, 0x63, 0xee, 0xa9}};

      /*!
      \brief Edge radius.
      */
      const GUID EdgeRadius = {0x35e25ddd, 0xfc88, 0x4f3e, {0x9a, 0xc4, 0x61, 0xd0, 0x93, 0x75, 0x2a, 0xf6}};

      /*!
      \brief Fillet radius.
      */
      const GUID FilletRadius = {0xbc834358, 0x43ba, 0x42d2, {0x9e, 0x5d, 0x26, 0xee, 0x11, 0x7a, 0x60, 0x49}};

      /*!
      \brief Flange slope.
      */
      const GUID FlangeSlope = {0xebe13d76, 0x1ae1, 0x4aa8, {0xac, 0xd7, 0x99, 0x09, 0x1a, 0x1c, 0x03, 0xf7}};

      /*!
      \brief Flange thickness.
      */
      const GUID FlangeThickness = {0x7017a292, 0xed07, 0x495d, {0xa8, 0x01, 0xcd, 0x3b, 0xf7, 0xb9, 0xd3, 0x28}};

      /*!
      \brief Flange width.
      */
      const GUID FlangeWidth = {0xde19484f, 0xb3ac, 0x4367, {0x8c, 0x41, 0xa9, 0xca, 0x74, 0x4e, 0xbd, 0xbf}};

      /*!
      \brief Web thickness.
      */
      const GUID WebThickness = {0x7656ab1a, 0xab27, 0x48e3, {0x99, 0x46, 0x21, 0x7f, 0x0e, 0x94, 0x19, 0x17}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace LShapeParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup LShapeParameters L-Shape profile parameters
      *  @{
      */

      /*!
      \brief Depth.
      */
      const GUID Depth = {0xebbee30a, 0xb521, 0x4abe, {0xab, 0x1d, 0xaf, 0xc5, 0xdc, 0x63, 0xee, 0xa9}};

      /*!
      \brief Edge radius.
      */
      const GUID EdgeRadius = {0x35e25ddd, 0xfc88, 0x4f3e, {0x9a, 0xc4, 0x61, 0xd0, 0x93, 0x75, 0x2a, 0xf6}};

      /*!
      \brief Fillet radius.
      */
      const GUID FilletRadius = {0xbc834358, 0x43ba, 0x42d2, {0x9e, 0x5d, 0x26, 0xee, 0x11, 0x7a, 0x60, 0x49}};

      /*!
      \brief Leg slope.
      */
      const GUID LegSlope = {0xd3aa6219, 0xb41c, 0x4c7b, {0x8c, 0xe7, 0x0c, 0x61, 0xe5, 0xef, 0x84, 0x59}};

      /*!
      \brief Thickness.
      */
      const GUID Thickness = {0x8d7e3f79, 0x59eb, 0x4add, {0xbe, 0x19, 0x47, 0xba, 0xbc, 0x3a, 0x08, 0x17}};

      /*!
      \brief Width.
      */
      const GUID Width = {0x31907aa2, 0xd5f6, 0x4261, {0x9a, 0xf2, 0x89, 0xc2, 0xdf, 0x93, 0x45, 0xd0}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace TriangleParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup TriangleParameters Triangle profile parameters
      *  @{
      */

      /*!
      \brief Length.
      */
      const GUID Length = {0x357e1c14, 0x8198, 0x4936, {0x99, 0x68, 0x1f, 0x7d, 0xc8, 0x4d, 0x40, 0xd8}};

      /*!
      \brief Width.
      */
      const GUID Width = {0x31907aa2, 0xd5f6, 0x4261, {0x9a, 0xf2, 0x89, 0xc2, 0xdf, 0x93, 0x45, 0xd0}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace OneBevelGussetParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup OneBevelGussetParameters One bevel gusset profile parameters
      *  @{
      */

      /*!
      \brief Bevel length.
      */
      const GUID BevelLength = {0x9f9d551d, 0xce05, 0x41ec, {0x9a, 0x1e, 0x81, 0xfc, 0xd6, 0x40, 0x43, 0xb2}};

      /*!
      \brief Bevel width.
      */
      const GUID BevelWidth = {0x7dfd3f3a, 0x76a2, 0x46b1, {0xa9, 0x44, 0x28, 0xfa, 0x1f, 0x86, 0x85, 0x55}};

      /*!
      \brief Plate length.
      */
      const GUID Length = {0x151da551, 0x9c9b, 0x4eb2, {0xac, 0xab, 0x9a, 0x40, 0xae, 0x58, 0x28, 0x27}};

      /*!
      \brief Plate width.
      */
      const GUID Width = {0xe46e3df2, 0x63e1, 0x45ab, {0xb5, 0xc8, 0xbe, 0x59, 0xc4, 0x24, 0x7f, 0xba}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace TwoBevelGussetParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup TwoBevelGussetParameters Two bevel gusset profile parameters
      *  @{
      */

      /*!
      \brief Bevel length.
      */
      const GUID BevelLength = {0x9f9d551d, 0xce05, 0x41ec, {0x9a, 0x1e, 0x81, 0xfc, 0xd6, 0x40, 0x43, 0xb2}};

      /*!
      \brief Bevel width.
      */
      const GUID BevelWidth = {0x7dfd3f3a, 0x76a2, 0x46b1, {0xa9, 0x44, 0x28, 0xfa, 0x1f, 0x86, 0x85, 0x55}};

      /*!
      \brief Plate length.
      */
      const GUID Length = {0x151da551, 0x9c9b, 0x4eb2, {0xac, 0xab, 0x9a, 0x40, 0xae, 0x58, 0x28, 0x27}};

      /*!
      \brief Plate width.
      */
      const GUID Width = {0xe46e3df2, 0x63e1, 0x45ab, {0xb5, 0xc8, 0xbe, 0x59, 0xc4, 0x24, 0x7f, 0xba}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace FourBevelGussetParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup FourBevelGussetParameters Four bevel gusset profile parameters
      *  @{
      */

      /*!
      \brief Bevel length.
      */
      const GUID BevelLength = {0x9f9d551d, 0xce05, 0x41ec, {0x9a, 0x1e, 0x81, 0xfc, 0xd6, 0x40, 0x43, 0xb2}};

      /*!
      \brief Bevel width.
      */
      const GUID BevelWidth = {0x7dfd3f3a, 0x76a2, 0x46b1, {0xa9, 0x44, 0x28, 0xfa, 0x1f, 0x86, 0x85, 0x55}};

      /*!
      \brief Plate length.
      */
      const GUID Length = {0x151da551, 0x9c9b, 0x4eb2, {0xac, 0xab, 0x9a, 0x40, 0xae, 0x58, 0x28, 0x27}};

      /*!
      \brief Plate width.
      */
      const GUID Width = {0xe46e3df2, 0x63e1, 0x45ab, {0xb5, 0xc8, 0xbe, 0x59, 0xc4, 0x24, 0x7f, 0xba}};
      /** @}*/
      /** @}*/
      /** @}*/
    }

    namespace TrapeziumParameters
    {
      /** \addtogroup Constants Constants
      *  @{
      */

      /** \addtogroup ProfileParameters Profile parameters
      *  @{
      */

      /** \addtogroup TrapeziumParameters Trapezium profile parameters
      *  @{
      */

      /*!
      \brief Trapezium width.
      */
      const GUID Width = {0x52fc6b49, 0x50a6, 0x4f17, {0x87, 0x92, 0xb1, 0x5f, 0x1b, 0xc0, 0xe4, 0x4a}};

      /*!
      \brief Trapezium bevel width.
      */
      const GUID BevelWidth = {0xb5c1f546, 0xf88d, 0x49df, {0xb5, 0x82, 0xf2, 0xf0, 0x32, 0x2a, 0x7e, 0x23}};

      /*!
      \brief Trapezium length.
      */
      const GUID Length = {0xdb309ee2, 0x1bd8, 0x4629, {0xbb, 0x40, 0xa5, 0x26, 0xc4, 0x0f, 0x05, 0x47}};
      /** @}*/
      /** @}*/
      /** @}*/
    }
  }
}