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
  namespace Quantities
  {
    /** \addtogroup Constants Constants
    *  @{
    */

    /** \addtogroup Quantities Quantities
    *  @{
    * 
    * \defgroup QuantityTypes Quantity types
    */
    

    /*!
    \brief The area of an object. For windows and doors it equals the area of the cross section along the center line.
    */
    const GUID Area = {0x025f4cef, 0x7b6d, 0x45d9, {0x99, 0xe6, 0x2c, 0xd8, 0x51, 0x30, 0x6e, 0x03}};

    /*!
    \brief The number of details.
    */
    const GUID Count = {0xca9715c4, 0x6111, 0x4fb7, {0xa1, 0x59, 0x24, 0x05, 0xf5, 0xa0, 0xbb, 0x92}};

    /*!
    \brief The overall cross section (or profile) height of an object.
    */
    const GUID CrossSectionOverallHeight = {0xc1e657ad, 0x9dfe, 0x4b17, {0x84, 0xdc, 0x5a, 0x08, 0x02, 0x49, 0x85, 0x36}};

    /*!
    \brief The overall cross section (or profile) width of an object.
    */
    const GUID CrossSectionOverallWidth = {0x2952d91e, 0xbc58, 0x4a94, {0x83, 0x2b, 0xf5, 0x83, 0xc2, 0x2e, 0xfb, 0x44}};

    /*!
    \brief The area of all glasses of the window or door.
    */
    const GUID GlazingArea = {0x11e1deb2, 0x2030, 0x4f37, {0xb6, 0x33, 0x3a, 0x7a, 0xe1, 0x62, 0x43, 0x7a}};

    /*!
    \brief The gross area of an object or a layer. For a roof it equals all exterior roof slab surfaces.
    */
    const GUID GrossArea = {0x69b66c34, 0xd411, 0x422d, {0xbd, 0x4a, 0xca, 0xc3, 0xf6, 0x84, 0x6f, 0xd8}};

    /*!
    \brief The gross ceiling area of a room, including the area covered by elements inside the room (openings, stairs, columns, etc.).
    */
    const GUID GrossCeilingArea = {0x3e5395c2, 0x5f6b, 0x4d58, {0x83, 0x49, 0x14, 0x19, 0xa2, 0x9a, 0x47, 0xb9}};

    /*!
    \brief Area of the cross section, including interior space.
    */
    const GUID GrossCrossSectionArea = {0xb38f4236, 0x165a, 0x45ab, {0x8b, 0x96, 0xec, 0x01, 0x75, 0x34, 0x34, 0x04}};

    /*!
    \brief The gross floor area of an object. For a room it equals the sum of all floor areas covered by the room. It normally includes the area covered by elements inside the room (columns, inner walls, etc.).
    */
    const GUID GrossFloorArea = {0x89ab9b57, 0x91b1, 0x4f4a, {0x9a, 0x45, 0x9c, 0x93, 0x58, 0x82, 0x23, 0x1d}};

    /*!
    \brief The gross mass of an object or a layer, excluding any processing features (cut-outs, etc.) or openings and recesses.
    */
    const GUID GrossMass = {0xe074e28b, 0x0537, 0x4e37, {0x84, 0x5a, 0xc7, 0x31, 0x58, 0x43, 0xee, 0x73}};

    /*!
    \brief The gross perimeter of an object. For a room it equals the gross perimeter at the floor level of the room, i.e. all sides of the room, including the perimeter parts that are created by virtual boundaries and openings.
    */
    const GUID GrossPerimeter = {0xeb5bd744, 0x3c80, 0x46a2, {0xb4, 0x91, 0x2c, 0xa4, 0xf1, 0x1d, 0xd1, 0x3d}};

    /*!
    \brief The gross area along the center line of an object or a layer, excluding any processing features (cut-outs, etc.) or openings and recesses.
    */
    const GUID GrossSideArea = {0x0003e98a, 0xa2f7, 0x4477, {0x89, 0xc9, 0x3e, 0x9e, 0xf6, 0x53, 0x3b, 0xe3}};

    /*!
    \brief The gross area along the extreme left line of an object or a layer, excluding any processing features (cut-outs, etc.) or openings and recesses.
    */
    const GUID GrossSideAreaLeft = {0x269e7b41, 0x3dd9, 0x42d1, {0xb0, 0xd0, 0x07, 0x4e, 0x89, 0xa3, 0xa2, 0x83}};

    /*!
    \brief The gross area along the extreme right line of an object or a layer, excluding any processing features (cut-outs, etc.) or openings and recesses.
    */
    const GUID GrossSideAreaRight = {0x9c34e7be, 0x27f7, 0x4950, {0xa5, 0x1d, 0xdc, 0x2d, 0x5d, 0xa8, 0xf3, 0xe8}};

    /*!
    \brief The gross volume of an object. For a room it includes all areas enclosed by the room (normally including the volume of construction elements inside the room).
    */
    const GUID GrossVolume = {0xda41f09a, 0x0e02, 0x40c7, {0x95, 0x47, 0x2a, 0x0f, 0x55, 0xb6, 0x00, 0x78}};

    /*!
    \brief The gross wall area of a room. It equals the sum of all perpendicular covering areas in a space that are considered without subtraction of openings (windows, doors, stairs, etc.).
    */
    const GUID GrossWallArea = {0x4144973d, 0xc4b7, 0x4f11, {0xab, 0x48, 0x87, 0x94, 0xc9, 0xbe, 0xae, 0x43}};

    /*!
    \brief The area of the inner surface of an object. For holes it equals the area of the faces of an object (or objects) formed by cutting out the hole.
    */
    const GUID InnerSurfaceArea = {0xa5ca8dfb, 0x13c6, 0x408c, {0xa1, 0xc0, 0x61, 0xe6, 0x70, 0x26, 0xb3, 0x6b}};

    /*!
    \brief The area of the inner surface of the window or door that is exterior relative to the frame i.e. the area of the faces of the wall (or walls) formed by cutting out the window that are exterior relative to the center line of the frame.
    */
    const GUID InnerSurfaceExternalArea = {0x7a643dc2, 0x5524, 0x489d, {0x97, 0xb3, 0x70, 0x11, 0xdc, 0xbf, 0xff, 0x48}};

    /*!
    \brief The area of the inner surface of a window or a door that is interior relative to the frame i.e. the area of the faces of the wall (or walls) formed by cutting out the window that are interior relative to the center line of the frame.
    */
    const GUID InnerSurfaceInternalArea = {0x1201a2e0, 0xbfb7, 0x4b28, {0x88, 0xf6, 0x92, 0x35, 0x71, 0x97, 0x28, 0x90}};

    /*!
    \brief The total top surface area of an object or a layer, excluding any processing features (openings, cut-outs, etc.) or recesses.
    */
    const GUID NetArea = {0x0aab4bb0, 0x4645, 0x48d6, {0x9d, 0xcb, 0x2a, 0xca, 0x48, 0x57, 0x7e, 0x47}};

    /*!
    \brief The net ceiling area of a room, excluding the area covered by elements inside the room (openings, stairs, columns, etc.).
    */
    const GUID NetCeilingArea = {0xe6265c5c, 0x7692, 0x49bd, {0xb7, 0xa1, 0x0a, 0x5f, 0x45, 0x2f, 0xee, 0xdd}};

    /*!
    \brief Area of the cross section, excluding the interior space.
    */
    const GUID NetCrossSectionArea = {0x5f1efe77, 0x5e2e, 0x450a, {0xa4, 0x26, 0xef, 0xef, 0x5b, 0x34, 0x6e, 0xcc}};

    /*!
    \brief The net floor area of an object.
    */
    const GUID NetFloorArea = {0xea60d526, 0xb527, 0x4896, {0x8e, 0x4c, 0xc8, 0x4a, 0x84, 0x62, 0xb3, 0xcc}};

    /*!
    \brief The net footprint area of an object or a layer, excluding any processing features (cut-outs, etc.) or recesses.
    */
    const GUID NetFootprintArea = {0x65bf3096, 0xb610, 0x4fb0, {0xb6, 0x03, 0x9e, 0x1f, 0xd5, 0xc2, 0x10, 0x95}};

    /*!
    \brief The total net mass of an object or a layer, taking into account possible processing features (cut-outs, etc.) or openings and recesses.
    */
    const GUID NetMass = {0xf9230d52, 0x3d8d, 0x42f0, {0xb4, 0x98, 0x5f, 0x80, 0x37, 0x61, 0x0c, 0x01}};

    /*!
    \brief The net perimeter of an object. Usually is used to determine the length of a skirting board.
    */
    const GUID NetPerimeter = {0x3560988c, 0xca06, 0x4028, {0xa8, 0x21, 0x72, 0x6b, 0xab, 0x03, 0x85, 0x36}};

    /*!
    \brief The area of the cross-section along the center line of an object or a layer, taking into account possible processing features (cut-outs, etc.) or openings and recesses.
    */
    const GUID NetSideArea = {0x6d692b46, 0xfc72, 0x4696, {0xa5, 0x5e, 0x1d, 0x34, 0x69, 0xaa, 0x9d, 0x8e}};

    /*!
    \brief The area of the cross-section along the extreme left line of an object or a layer, taking into account possible processing features (cut-outs, etc.) or openings and recesses.
    */
    const GUID NetSideAreaLeft = {0x015076c9, 0x4040, 0x45a0, {0x87, 0xbe, 0xfa, 0x41, 0x24, 0xf6, 0xcd, 0x4e}};

    /*!
    \brief The area of the cross-section along the extreme right line of an object or a layer, taking into account possible processing features (cut-outs, etc.) or openings and recesses.
    */
    const GUID NetSideAreaRight = {0x23e7d323, 0xfc29, 0x4b06, {0x8c, 0xe7, 0x1b, 0xcd, 0x2a, 0x20, 0xf0, 0x29}};

    /*!
    \brief The total net volume of an object or a layer, taking into account possible processing features (cut-outs, etc.) or openings and recesses.
    */
    const GUID NetVolume = {0x043401f3, 0x0b2f, 0x402a, {0xac, 0xa0, 0x82, 0x64, 0x36, 0x82, 0x24, 0x05}};

    /*!
    \brief The net wall area of a room. It equals the sum of all perpendicular covering areas in a space that are considered with subtraction of openings (windows, doors, stairs, etc.).
    */
    const GUID NetWallArea = {0xc2975e1e, 0x3293, 0x4ad1, {0x81, 0x36, 0x31, 0x6d, 0x19, 0x1b, 0x75, 0xcc}};

    /*!
    \brief The nominal area of an object (for Ramp and Stair it is equal to their horizontal projection).
    */
    const GUID NominalArea = {0xfb351198, 0x1a4f, 0x4815, {0x95, 0x3e, 0x17, 0x7c, 0x17, 0xe7, 0x64, 0x1c}};

    /*!
    \brief The nominal height of an object or a layer.
    */
    const GUID NominalHeight = {0xe8f1a615, 0x3b0c, 0x401c, {0xad, 0x1f, 0x75, 0x26, 0xf2, 0xf0, 0x73, 0xe2}};

    /*!
    \brief The total nominal center line length of an object or a layer.
    */
    const GUID NominalLength = {0x452f15e3, 0x50e0, 0x4da6, {0x91, 0x55, 0x56, 0x7a, 0x00, 0xd2, 0xd5, 0xb7}};

    /*!
    \brief The nominal thickness of an object or a layer.
    */
    const GUID NominalThickness = {0xd74737a8, 0xdfce, 0x4966, {0xb0, 0x44, 0x2c, 0x20, 0xae, 0x9f, 0x52, 0xfb}};

    /*!
    \brief The nominal width of an object.
    */
    const GUID NominalWidth = {0x17b09070, 0x9ffe, 0x4b1f, {0xbc, 0xc9, 0x6c, 0xb2, 0x3f, 0xb1, 0xd6, 0xec}};

    /*!
    \brief The total number of risers included in a stair.
    */
    const GUID NumberOfRiser = {0xe1052ec8, 0xbbfe, 0x4a20, {0xb0, 0x93, 0xc2, 0x75, 0x26, 0x13, 0xae, 0x80}};

    /*!
    \brief The total number of treads included in a stair.
    */
    const GUID NumberOfTreads = {0x5cb8445e, 0x8543, 0x484a, {0xb4, 0xba, 0x0f, 0x33, 0x43, 0xaa, 0x1f, 0x3a}};

    /*!
    \brief The total area of extruded surfaces of an object (not taking into account the end cap areas), normally calculated as perimeter * length.
    */
    const GUID OuterSurfaceArea = {0xde1b2227, 0x310d, 0x4652, {0xa7, 0x93, 0xc7, 0x99, 0xc5, 0xbe, 0x70, 0x36}};

    /*!
    \brief The overall depth measure. It equals the depth of the bounding box of an object.
    */
    const GUID OverallDepth = {0x9210a311, 0xa2f8, 0x4741, {0xaa, 0x51, 0xbf, 0x04, 0xae, 0x4d, 0x84, 0x25}};

    /*!
    \brief The overall height measure. It equals the height of the bounding box of an object.
    */
    const GUID OverallHeight = {0xff5dea01, 0x7a9a, 0x447b, {0x95, 0x42, 0x14, 0xb6, 0x51, 0xdd, 0x84, 0x84}};

    /*!
    \brief The overall length measure. It equals the length of the bounding box of an object.
    */
    const GUID OverallLength = {0x337e5138, 0x9799, 0x45cf, {0x94, 0xf3, 0x5f, 0xb6, 0xb4, 0xae, 0x3d, 0xe5}};

    /*!
    \brief The overall width measure. It equals the width of the bounding box of an object.
    */
    const GUID OverallWidth = {0xc5501a9d, 0x2f69, 0x4990, {0xbb, 0xf2, 0xbf, 0xda, 0xaf, 0x6e, 0x16, 0xda}};

    /*!
    \brief The perimeter of an object.
    */
    const GUID Perimeter = {0x2c072284, 0x132e, 0x4440, {0x81, 0x78, 0xe0, 0x4f, 0x64, 0xb7, 0x33, 0x20}};

    /*!
    \brief The number of reinforcement units.

    \sa IObjectReinforcementModel, IReinforcementUnitUsage
    */
    const GUID ReinforcementUnitCount = {0x91acc5e5, 0xc678, 0x4224, {0xaa, 0x1d, 0xf5, 0x69, 0xa9, 0xe5, 0xec, 0xbf}};

    /*!
    \brief The elevation of object's baseline bottom counted from absolute zero.
    */
    const GUID RelativeObjectBaselineBottomElevation = {0x8745b6cc, 0xfb9d, 0x4171, {0x84, 0xc1, 0x3f, 0xf0, 0xd8, 0x8e, 0xae, 0x16}};

    /*!
    \brief The elevation of object's baseline top counted from absolute zero.
    */
    const GUID RelativeObjectBaselineTopElevation = {0x3c9de0a7, 0xbe69, 0x43f7, {0x9e, 0xb4, 0x72, 0xb2, 0x31, 0x35, 0x02, 0xf4}};

    /*!
    \brief The elevation of object bottom counted from absolute zero.
    */
    const GUID RelativeObjectBottomElevation = {0xe17d805b, 0x0164, 0x480a, {0x84, 0x9b, 0x64, 0xfd, 0x02, 0x2e, 0xc1, 0x7a}};

    /*!
    \brief The elevation of object top counted from absolute zero.
    */
    const GUID RelativeObjectTopElevation = {0x3ca98238, 0xa2b5, 0x424a, {0xa5, 0x79, 0x6a, 0x0d, 0x66, 0xef, 0x07, 0x5a}};

    /*!
    \brief The total number of corresponding sheets.
    */
    const GUID SheetCount = {0xec396134, 0x52c2, 0x4527, {0x90, 0xea, 0x46, 0x29, 0x99, 0xf0, 0x2f, 0x1c}};

    /*!
    \brief The ordinal number of a sheet.
    */
    const GUID SheetNumber = {0x4c19f51b, 0x9732, 0x4d4a, {0x95, 0x6d, 0xce, 0x0a, 0xba, 0x12, 0x85, 0x9d}};

    /*!
    \brief The angle measured between a horizontal plane and a line.
    */
    const GUID SlopeAngle = {0x653f7d66, 0x5890, 0x426d, {0xa8, 0x9d, 0x13, 0xab, 0x0d, 0x7a, 0x1c, 0xc1}};

    /*!
    \brief The length of all Conductors in a Line Electrical Circuit.
    */
    const GUID TotalLengthOfConductors = {0x6686a358, 0x9951, 0x4d62, {0xa4, 0x4f, 0x9a, 0x10, 0xfa, 0x18, 0x62, 0x8e}};

    /*!
    \brief The total rebar length.

    - For a model object, equals the length of all rebars of all styles used in the object, including any rebars used in reinforcement units.
    - For a rebar usage, equals the length of all rebars of the corresponding style used in the object, excluding the rebars used in reinforcement units. (Reinforcement units have their own rebar usages.)

    \sa IObjectReinforcementModel, IRebarUsage
    */
    const GUID TotalRebarLength = {0x198ff2a0, 0x1c0e, 0x4808, {0x89, 0x45, 0x73, 0x4f, 0x6f, 0x83, 0xdc, 0xe7}};

    /*!
    \brief The total rebar mass.

     - For a model object, equals the mass of all rebars of all styles used in the object, including any rebars used in reinforcement units.
     - For a rebar usage, equals the mass of all rebars of the corresponding style used in the object, excluding the rebars used in reinforcement units. (Reinforcement units have their own rebar usages.)

     \sa IObjectReinforcementModel, IRebarUsage
    */
    const GUID TotalRebarMass = {0xf1f263af, 0x3a0f, 0x490c, {0x89, 0x46, 0x7e, 0x1f, 0xce, 0x32, 0x81, 0x79}};

    /*!
    \brief The total area of an object or a layer.
    */
    const GUID TotalSurfaceArea = {0x63afa0b2, 0x3dc4, 0x4500, {0x9c, 0xa5, 0xf4, 0x6f, 0xc0, 0xae, 0x93, 0x5a}};

    /*!
    \brief Overall volume measure.

    For an \ref Renga::EntityTypes::Opening "Opening", it equals the total volume of all object fragments cut by the opening.
    Volumes of overlapped openings are computed independently, i.e. if several openings cut a shared part,
    its volume will take part in calculation for all of the openings.
    */
    const GUID Volume = {0x6e63058d, 0x0ab3, 0x4abd, {0xa9, 0xba, 0x57, 0x4e, 0x17, 0x46, 0xc5, 0xad}};
    /** @} */

    /** @} */
  }
}