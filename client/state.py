from typing import Callable, Optional

user: Optional[dict] = None
is_guest: bool = False
_navigator: Optional[Callable[[str], None]] = None
_current_route: str = "catalog"
_current_course: Optional[int] = None


def set_user(u: Optional[dict]):
    global user, is_guest
    user = u
    if u is not None:
        is_guest = False


def login_as_guest():
    global user, is_guest
    user = None
    is_guest = True


def logout():
    global user, is_guest
    user = None
    is_guest = False


def bind_navigator(fn: Callable[[str], None]):
    global _navigator
    _navigator = fn


def go(route: str):
    global _current_route
    _current_route = route
    if _navigator:
        _navigator(route)